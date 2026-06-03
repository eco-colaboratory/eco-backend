using Application.DTOs.Vitality;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/vitality")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class VitalityController : ControllerBase
    {
        private readonly IVitalityService _vitalityService;

        public VitalityController(IVitalityService vitalityService)
        {
            _vitalityService = vitalityService;
        }

        [HttpGet("status")]
        [ProducesResponseType(typeof(ApiResponse<VitalityStatusDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> GetStatus()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _vitalityService.GetStatusAsync(userId);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpPost("claim")]
        [ProducesResponseType(typeof(ApiResponse<VitalityClaimResultDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 409)]
        public async Task<IActionResult> Claim()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _vitalityService.ClaimAsync(userId);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
