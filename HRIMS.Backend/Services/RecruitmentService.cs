using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using HRIMS.Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Backend.Services
{
    public interface IRecruitmentService
    {
        Task<IEnumerable<JobOpeningDto>> GetAllJobsAsync();
        Task<JobOpeningDto> CreateJobAsync(CreateJobOpeningDto model);
        Task<IEnumerable<CandidateDto>> GetCandidatesForJobAsync(int jobId);
        Task<CandidateDto> CreateCandidateAsync(CreateCandidateDto model);
        Task<bool> UpdateCandidateStatusAsync(int candidateId, string status);
        Task<bool> ConvertToEmployeeAsync(int candidateId);
    }

    public class RecruitmentService : IRecruitmentService
    {
        private readonly AppDbContext _context;

        public RecruitmentService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<JobOpeningDto>> GetAllJobsAsync()
        {
            return await _context.JobOpenings.Include(j => j.Department)
                .Select(j => new JobOpeningDto
                {
                    Id = j.Id,
                    Title = j.Title,
                    DepartmentId = j.DepartmentId,
                    DepartmentName = j.Department != null ? j.Department.Name : null,
                    Status = j.Status,
                    CreatedDate = j.CreatedDate
                }).ToListAsync();
        }

        public async Task<JobOpeningDto> CreateJobAsync(CreateJobOpeningDto model)
        {
            var job = new JobOpening { Title = model.Title, DepartmentId = model.DepartmentId };
            _context.JobOpenings.Add(job);
            await _context.SaveChangesAsync();
            return new JobOpeningDto { Id = job.Id, Title = job.Title, Status = job.Status };
        }

        public async Task<IEnumerable<CandidateDto>> GetCandidatesForJobAsync(int jobId)
        {
            return await _context.Candidates.Where(c => c.JobOpeningId == jobId)
                .Select(c => new CandidateDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Email = c.Email,
                    JobOpeningId = c.JobOpeningId,
                    Status = c.Status,
                    AppliedDate = c.AppliedDate
                }).ToListAsync();
        }

        public async Task<CandidateDto> CreateCandidateAsync(CreateCandidateDto model)
        {
            var candidate = new Candidate
            {
                Name = model.Name,
                Email = model.Email,
                JobOpeningId = model.JobOpeningId
            };
            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();
            return new CandidateDto { Id = candidate.Id, Name = candidate.Name, Email = candidate.Email, Status = candidate.Status };
        }

        public async Task<bool> UpdateCandidateStatusAsync(int candidateId, string status)
        {
            var c = await _context.Candidates.FindAsync(candidateId);
            if (c == null) return false;
            c.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ConvertToEmployeeAsync(int candidateId)
        {
            var c = await _context.Candidates.Include(x => x.JobOpening).FirstOrDefaultAsync(x => x.Id == candidateId);
            if (c == null || c.Status != "Hired") return false;

            var emp = new Employee
            {
                FullName = c.Name,
                Email = c.Email,
                DepartmentId = c.JobOpening?.DepartmentId ?? 1,
                Role = "Employee",
                DateOfJoining = DateTime.UtcNow,
                Status = "Active"
            };

            _context.Employees.Add(emp);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
