using Application.Helpers;
using Application.Interfaces;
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
    }
}