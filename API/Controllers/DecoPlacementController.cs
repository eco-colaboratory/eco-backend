using Application.DTOs.DecoPlacement;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/deco-placements")]
    [Authorize]
    public class DecoPlacementController : ControllerBase
    {
        private readonly IDecoPlacementService _service;

        public DecoPlacementController(IDecoPlacementService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DecoPlacementDto>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> Place([FromBody] PlaceDecoRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.PlaceAsync(userId, request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return StatusCode(201, success);
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<DecoPlacementDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> GetByScene([FromQuery] string scene)
        {
            if (string.IsNullOrWhiteSpace(scene))
                return BadRequest(ApiError.Create(400, Constant.Error.InvalidSceneName));

            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.GetBySceneAsync(userId, scene);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }

        [HttpPatch("batch-move")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> BatchMove([FromBody] BatchMoveDecoRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.BatchMoveAsync(userId, request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(typeof(ApiResponse<string>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> Recall(Guid id)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrEmpty(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.RecallAsync(userId, id);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }
    }
}
