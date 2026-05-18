using Application.DTOs.Auth;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponse>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var (successResponse, errorResponse) = await _userService.Login(request);

            if (errorResponse != null)
            {
                return Unauthorized(errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiResponse<RegisterResponse>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            var (successResponse, errorResponse) = await _userService.Register(request);

            if (errorResponse != null)
            {
                return BadRequest(errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ApiResponse<RefreshTokenResponse>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            var (successResponse, errorResponse) = await _userService.RefreshToken(request);

            if (errorResponse != null)
            {
                return Unauthorized(errorResponse);
            }

            return Ok(successResponse);
        }
    }
}