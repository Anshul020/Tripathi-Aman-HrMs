using HRIMS.Backend.DTOs;
using HRIMS.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HRIMS.Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        public AnalyticsController(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardStatsDto>> GetStats() => Ok(await _analyticsService.GetDashboardStatsAsync());
    }

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PerformanceController : ControllerBase
    {
        private readonly IPerformanceService _performanceService;

        public PerformanceController(IPerformanceService performanceService)
        {
            _performanceService = performanceService;
        }

        [HttpGet("employee/{id}")]
        public async Task<ActionResult<IEnumerable<PerformanceReviewDto>>> GetForEmployee(int id) => Ok(await _performanceService.GetReviewsForEmployeeAsync(id));

        [HttpPost]
        public async Task<ActionResult<PerformanceReviewDto>> Create(CreatePerformanceReviewDto model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
            return Ok(await _performanceService.CreateReviewAsync(model, userId));
        }
    }
}
