using Application.DTOs.Garden;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Garden endpoints — Player role only. Admin/SuperAdmin receive 403 (they have no gardens).
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class GardenController : ControllerBase
    {
        private readonly IGardenService _gardenService;

        public GardenController(IGardenService gardenService)
        {
            _gardenService = gardenService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<GardenStateDto>), 200)]
        public async Task<IActionResult> GetGarden()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _gardenService.GetOrCreateGardenAsync(userId);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPost("plots/{plotId}/plant")]
        [ProducesResponseType(typeof(ApiResponse<PlotDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> PlantFlower(string plotId, [FromBody] PlantRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _gardenService.PlantFlowerAsync(userId, plotId, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPost("plots/{plotId}/care")]
        [ProducesResponseType(typeof(ApiResponse<CareResponseDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> CareForFlower(string plotId, [FromBody] CareRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _gardenService.CareForFlowerAsync(userId, plotId, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPost("plots/{plotId}/harvest")]
        [ProducesResponseType(typeof(ApiResponse<HarvestRewardDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> HarvestFlower(string plotId)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _gardenService.HarvestFlowerAsync(userId, plotId);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpPost("plots/{plotId}/dig-up")]
        [ProducesResponseType(typeof(ApiResponse<DigUpRewardDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> DigUpFlower(string plotId)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _gardenService.DigUpFlowerAsync(userId, plotId);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }
    }
}
