using Application.DTOs.Auth;
using Application.DTOs.User;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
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

        [HttpGet("profile")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetProfile()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));
            }

            var (successResponse, errorResponse) = await _userService.GetProfileAsync(userId);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 403) return StatusCode(403, errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPut("profile")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));
            }

            var (successResponse, errorResponse) = await _userService.UpdateProfileAsync(userId, request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 403) return StatusCode(403, errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPut("avatar-index")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UpdateAvatarIndex([FromBody] UpdateAvatarIndexRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));
            }

            var (successResponse, errorResponse) = await _userService.UpdateAvatarIndexAsync(userId, request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPut("character")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UpdateCharacterIndex([FromBody] UpdateCharacterIndexRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _userService.UpdateCharacterIndexAsync(userId, request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost("initial-character")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> SelectInitialCharacter([FromBody] UpdateCharacterIndexRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _userService.SelectInitialCharacterAsync(userId, request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPut("change-password")]
        [Authorize(Roles = "Player")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));
            }

            var (successResponse, errorResponse) = await _userService.ChangePasswordAsync(userId, request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 403) return StatusCode(403, errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }
    }
}
// test cicd github
