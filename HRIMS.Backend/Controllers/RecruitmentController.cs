using HRIMS.Backend.DTOs;
using HRIMS.Backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Backend.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RecruitmentController : ControllerBase
    {
        private readonly IRecruitmentService _recruitmentService;

        public RecruitmentController(IRecruitmentService recruitmentService)
        {
            _recruitmentService = recruitmentService;
        }

        [HttpGet("jobs")]
        public async Task<ActionResult<IEnumerable<JobOpeningDto>>> GetJobs() => Ok(await _recruitmentService.GetAllJobsAsync());

        [HttpPost("jobs")]
        public async Task<ActionResult<JobOpeningDto>> CreateJob(CreateJobOpeningDto model) => Ok(await _recruitmentService.CreateJobAsync(model));

        [HttpGet("candidates/{jobId}")]
        public async Task<ActionResult<IEnumerable<CandidateDto>>> GetCandidates(int jobId) => Ok(await _recruitmentService.GetCandidatesForJobAsync(jobId));

        [HttpPost("candidates")]
        public async Task<ActionResult<CandidateDto>> CreateCandidate(CreateCandidateDto model) => Ok(await _recruitmentService.CreateCandidateAsync(model));

        [HttpPatch("candidates/{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string status)
        {
            var success = await _recruitmentService.UpdateCandidateStatusAsync(id, status);
            return success ? NoContent() : NotFound();
        }

        [HttpPost("candidates/{id}/convert")]
        public async Task<IActionResult> Convert(int id)
        {
            var success = await _recruitmentService.ConvertToEmployeeAsync(id);
            return success ? Ok() : BadRequest("Candidate must be in 'Hired' status.");
        }
    }
}
