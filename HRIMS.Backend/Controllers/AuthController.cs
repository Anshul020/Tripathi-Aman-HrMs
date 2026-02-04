using Microsoft.AspNetCore.Identity;
using HRIMS.Backend.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using HRIMS.Backend.DTOs;
using HRIMS.Backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace HRIMS.Backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly UserManager<ApplicationUser> _userManager;

        public AuthController(IAuthService authService, UserManager<ApplicationUser> userManager)
        {
            _authService = authService;
            _userManager = userManager;
        }

        [HttpGet("test")]
        public async Task<IActionResult> Test()
        {
            var users = await _userManager.Users.Select(u => new { u.Email, u.UserName }).ToListAsync();
            return Ok(new { TotalUsers = users.Count, Users = users });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto model)
        {
            var result = await _authService.RegisterAsync(model);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            var result = await _authService.LoginAsync(model);
            if (result.IsSuccess) return Ok(result);
            return BadRequest(result); // Return BadRequest to allow frontend to see the error message in the body
        }
    }
}
