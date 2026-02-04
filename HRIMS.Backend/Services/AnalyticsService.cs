using HRIMS.Backend.Data;
using HRIMS.Backend.Data.Models;
using HRIMS.Backend.DTOs;
using Microsoft.EntityFrameworkCore;

namespace HRIMS.Backend.Services
{
    public interface IPerformanceService
    {
        Task<IEnumerable<PerformanceReviewDto>> GetReviewsForEmployeeAsync(int employeeId);
        Task<PerformanceReviewDto> CreateReviewAsync(CreatePerformanceReviewDto model, string reviewerId);
    }

    public class PerformanceService : IPerformanceService
    {
        private readonly AppDbContext _context;

        public PerformanceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PerformanceReviewDto>> GetReviewsForEmployeeAsync(int employeeId)
        {
            return await _context.PerformanceReviews
                .Where(r => r.EmployeeId == employeeId)
                .Select(r => new PerformanceReviewDto
                {
                    Id = r.Id,
                    EmployeeId = r.EmployeeId,
                    ReviewerId = r.ReviewerId,
                    ReviewDate = r.ReviewDate,
                    Rating = r.Rating,
                    Comments = r.Comments,
                    ReviewPeriod = r.ReviewPeriod
                }).ToListAsync();
        }

        public async Task<PerformanceReviewDto> CreateReviewAsync(CreatePerformanceReviewDto model, string reviewerId)
        {
            var review = new PerformanceReview
            {
                EmployeeId = model.EmployeeId,
                ReviewerId = reviewerId,
                Rating = model.Rating,
                Comments = model.Comments,
                ReviewPeriod = model.ReviewPeriod
            };
            _context.PerformanceReviews.Add(review);
            await _context.SaveChangesAsync();
            return new PerformanceReviewDto { Id = review.Id, EmployeeId = review.Id, Rating = review.Rating };
        }
    }

    public interface IAnalyticsService
    {
        Task<DashboardStatsDto> GetDashboardStatsAsync();
    }

    public class AnalyticsService : IAnalyticsService
    {
        private readonly AppDbContext _context;

        public AnalyticsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync()
        {
            var totalEmployees = await _context.Employees.CountAsync(e => e.Status == "Active");
            var startOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            var newHires = await _context.Employees.CountAsync(e => e.DateOfJoining >= startOfMonth);
            
            var resignedThisMonth = await _context.AttritionRecords.CountAsync(a => a.ExitDate >= startOfMonth);
            double attritionRate = totalEmployees > 0 ? (double)resignedThisMonth / totalEmployees * 100 : 0;

            var avgPerformance = await _context.PerformanceReviews.AnyAsync() 
                ? await _context.PerformanceReviews.AverageAsync(r => r.Rating) 
                : 0;

            return new DashboardStatsDto
            {
                TotalEmployees = totalEmployees,
                NewHiresMonth = newHires,
                AttritionRate = Math.Round(attritionRate, 2),
                AveragePerformance = Math.Round(avgPerformance, 2)
            };
        }
    }
}
