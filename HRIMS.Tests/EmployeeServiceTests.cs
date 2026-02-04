using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using HRIMS.Backend.DTOs;
using HRIMS.Backend.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;
using FluentAssertions;

namespace HRIMS.Tests
{
    public class EmployeeServiceTests
    {
        private AppDbContext GetDatabaseContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            var databaseContext = new AppDbContext(options);
            databaseContext.Database.EnsureCreated();
            return databaseContext;
        }

        [Fact]
        public async Task GetAllEmployeesAsync_ShouldReturnAllEmployees()
        {
            // Arrange
            var context = GetDatabaseContext();
            var dept = new Department { Id = 1, Name = "Engineering" };
            context.Departments.Add(dept);
            context.Employees.Add(new Employee { Id = 1, FullName = "John Doe", Email = "john@example.com", DepartmentId = 1, Status = "Active" });
            context.Employees.Add(new Employee { Id = 2, FullName = "Jane Smith", Email = "jane@example.com", DepartmentId = 1, Status = "Active" });
            await context.SaveChangesAsync();

            var service = new EmployeeService(context);

            // Act
            var result = await service.GetAllEmployeesAsync(null, null, null);

            // Assert
            result.Should().HaveCount(2);
            result.Should().Contain(e => e.FullName == "John Doe");
            result.Should().Contain(e => e.FullName == "Jane Smith");
        }

        [Fact]
        public async Task CreateEmployeeAsync_ShouldAddEmployee()
        {
            // Arrange
            var context = GetDatabaseContext();
            var dept = new Department { Id = 1, Name = "Engineering" };
            context.Departments.Add(dept);
            await context.SaveChangesAsync();

            var service = new EmployeeService(context);
            var model = new CreateEmployeeDto
            {
                FullName = "New Employee",
                Email = "new@example.com",
                DepartmentId = 1,
                Role = "Developer",
                DateOfJoining = DateTime.Now,
                Salary = 50000
            };

            // Act
            var result = await service.CreateEmployeeAsync(model);

            // Assert
            result.FullName.Should().Be("New Employee");
            context.Employees.Count().Should().Be(1);
        }
    }
}
