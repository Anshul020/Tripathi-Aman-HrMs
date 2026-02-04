using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using HRIMS.Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Backend.Services
{
    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync(string? searchTerm, int? departmentId, string? status);
        Task<EmployeeDto?> GetEmployeeByIdAsync(int id);
        Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto model);
        Task<bool> UpdateEmployeeAsync(int id, CreateEmployeeDto model);
        Task<bool> DeleteEmployeeAsync(int id);
    }

    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EmployeeDto>> GetAllEmployeesAsync(string? searchTerm, int? departmentId, string? status)
        {
            var query = _context.Employees.Include(e => e.Department).AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(e => e.FullName.Contains(searchTerm) || e.Email.Contains(searchTerm));
            }

            if (departmentId.HasValue)
            {
                query = query.Where(e => e.DepartmentId == departmentId.Value);
            }

            if (!string.IsNullOrEmpty(status))
            {
                query = query.Where(e => e.Status == status);
            }

            return await query.Select(e => new EmployeeDto
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                Role = e.Role,
                DateOfJoining = e.DateOfJoining,
                Salary = e.Salary,
                Status = e.Status
            }).ToListAsync();
        }

        public async Task<EmployeeDto?> GetEmployeeByIdAsync(int id)
        {
            var e = await _context.Employees.Include(e => e.Department).FirstOrDefaultAsync(x => x.Id == id);
            if (e == null) return null;

            return new EmployeeDto
            {
                Id = e.Id,
                FullName = e.FullName,
                Email = e.Email,
                Phone = e.Phone,
                DepartmentId = e.DepartmentId,
                DepartmentName = e.Department != null ? e.Department.Name : null,
                Role = e.Role,
                DateOfJoining = e.DateOfJoining,
                Salary = e.Salary,
                Status = e.Status
            };
        }

        public async Task<EmployeeDto> CreateEmployeeAsync(CreateEmployeeDto model)
        {
            var employee = new Employee
            {
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                DepartmentId = model.DepartmentId,
                Role = model.Role,
                DateOfJoining = model.DateOfJoining,
                Salary = model.Salary,
                Status = "Active"
            };

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            return await GetEmployeeByIdAsync(employee.Id) ?? new EmployeeDto(); // Should not be null
        }

        public async Task<bool> UpdateEmployeeAsync(int id, CreateEmployeeDto model)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            employee.FullName = model.FullName;
            employee.Email = model.Email;
            employee.Phone = model.Phone;
            employee.DepartmentId = model.DepartmentId;
            employee.Role = model.Role;
            employee.DateOfJoining = model.DateOfJoining;
            employee.Salary = model.Salary;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null) return false;

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
