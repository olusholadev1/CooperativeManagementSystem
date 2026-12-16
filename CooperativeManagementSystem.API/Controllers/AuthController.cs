
using Microsoft.AspNetCore.Mvc;
using CooperativeManagementSystem.API.DTOs;
using CooperativeManagementSystem.API.Interfaces;

namespace CooperativeManagementSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // POST: api/auth/register
        [HttpPost("register")]
        public async Task<ActionResult<AuthResponseDto>> Register(
            RegisterUserDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return Ok(result);
        }

        // POST: api/auth/login
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login(
            LoginUserDto dto)
        {
            var result = await _authService.LoginAsync(dto);

            return Ok(result);
        }
    }
}
