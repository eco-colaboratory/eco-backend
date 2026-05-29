using Application.DTOs.FocusSession;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/focus-sessions")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class FocusSessionsController : ControllerBase
    {
        private readonly IFocusSessionService _focusSessionService;

        public FocusSessionsController(IFocusSessionService focusSessionService)
        {
            _focusSessionService = focusSessionService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<FocusSessionDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        public async Task<IActionResult> CreateSession([FromBody] CreateFocusSessionRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _focusSessionService.CreateAsync(userId, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPatch("{id}/complete")]
        [ProducesResponseType(typeof(ApiResponse<FocusSessionDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> CompleteSession(string id, [FromBody] UpdateFocusSessionRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _focusSessionService.CompleteAsync(userId, id, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPatch("{id}/fail")]
        [ProducesResponseType(typeof(ApiResponse<FocusSessionDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> FailSession(string id, [FromBody] UpdateFocusSessionRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _focusSessionService.FailAsync(userId, id, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }
    }
}
