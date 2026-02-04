using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using Microsoft.AspNetCore.Identity;

namespace HRIMS.Backend.Data
{
    public static class DataSeeder
    {
        public static async Task SeedData(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            // Seed Roles
            string[] roles = { "Admin", "HR", "Manager", "Employee" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed Admin User
            var adminEmail = "admin@hrims.com";
            var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
            if (existingAdmin == null)
            {
                var adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "System Admin",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                    Console.WriteLine("Admin user seeded successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to seed Admin user: " + string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
            else
            {
                Console.WriteLine("Admin user already exists.");
            }

            // Seed Departments
            if (!context.Departments.Any())
            {
                context.Departments.AddRange(
                    new Department { Name = "Human Resources" },
                    new Department { Name = "Engineering" },
                    new Department { Name = "Sales" },
                    new Department { Name = "Marketing" }
                );
                await context.SaveChangesAsync();
            }

            // Seed Sample Employees
            if (!context.Employees.Any())
            {
                var hrDept = context.Departments.First(d => d.Name == "Human Resources");
                var engDept = context.Departments.First(d => d.Name == "Engineering");

                context.Employees.AddRange(
                    new Employee { FullName = "John Doe", Email = "john@example.com", DepartmentId = engDept.Id, Role = "Senior Developer", DateOfJoining = DateTime.Now.AddYears(-2), Salary = 90000 },
                    new Employee { FullName = "Jane Smith", Email = "jane@example.com", DepartmentId = hrDept.Id, Role = "HR Manager", DateOfJoining = DateTime.Now.AddYears(-1), Salary = 75000 }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
