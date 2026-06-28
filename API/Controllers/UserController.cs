using Application.Interfaces;
using Application.DTOs.User;
using Application.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("{userId}/ban")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> BanUser(string userId)
        {
            var (successResponse, errorResponse) = await _userService.BanUserAsync(userId);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 403) return StatusCode(403, errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost("{userId}/unban")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UnbanUser(string userId)
        {
            var (successResponse, errorResponse) = await _userService.UnbanUserAsync(userId);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 403) return StatusCode(403, errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<UserDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetAllPlayers([FromQuery] UserQueryParameters queryParams)
        {
            var (successResponse, errorResponse) = await _userService.GetAllPlayersAsync(queryParams);

            if (errorResponse != null)
            {
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpGet("{userId}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetUserById(string userId)
        {
            var (successResponse, errorResponse) = await _userService.GetUserByIdAsync(userId);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AdminCreateUser([FromBody] AdminCreateUserRequest request)
        {
            var (successResponse, errorResponse) = await _userService.AdminCreateUserAsync(request);

            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpPost("top-up-coin")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AdminTopUpCoin([FromBody] AdminTopUpCoinRequest request)
        {
            var (successResponse, errorResponse) = await _userService.AdminTopUpCoinAsync(request);

            if (errorResponse != null)
            {
                if (errorResponse.Code == 404) return NotFound(errorResponse);
                if (errorResponse.Code == 400) return BadRequest(errorResponse);
                return StatusCode(500, errorResponse);
            }

            return Ok(successResponse);
        }

        [HttpDelete("{userId}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> DeleteUserPermanently(string userId)
        {
            var (success, error) = await _userService.DeleteUserPermanentlyAsync(userId);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpPut("{userId}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AdminUpdateUser(string userId, [FromBody] AdminUpdateUserRequest request)
        {
            var (successResponse, errorResponse) = await _userService.AdminUpdateUserAsync(userId, request);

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