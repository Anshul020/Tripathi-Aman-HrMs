using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using HRIMS.Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Backend.Services
{
    public interface IDepartmentService
    {
        Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync();
        Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
        Task<DepartmentDto> CreateDepartmentAsync(string name);
    }

    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DepartmentDto>> GetAllDepartmentsAsync()
        {
            return await _context.Departments
                .Select(d => new DepartmentDto { Id = d.Id, Name = d.Name })
                .ToListAsync();
        }

        public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
        {
            var d = await _context.Departments.FindAsync(id);
            if (d == null) return null;
            return new DepartmentDto { Id = d.Id, Name = d.Name };
        }

        public async Task<DepartmentDto> CreateDepartmentAsync(string name)
        {
            var dept = new Department { Name = name };
            _context.Departments.Add(dept);
            await _context.SaveChangesAsync();
            return new DepartmentDto { Id = dept.Id, Name = dept.Name };
        }
    }
}
