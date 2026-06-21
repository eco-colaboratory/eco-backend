using Application.DTOs.GiftCode;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Admin endpoints for gift code CRUD operations. Phase 2 stub for TDD.
    /// </summary>
    [ApiController]
    [Route("api/admin/gift-codes")]
    [Authorize(Roles = $"{Constant.Roles.Admin},{Constant.Roles.SuperAdmin}")]
    public class AdminGiftCodesController : ControllerBase
    {
        private readonly IGiftCodeService _service;

        public AdminGiftCodesController(IGiftCodeService service)
        {
            _service = service;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<GiftCodeDto>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 409)]
        public async Task<IActionResult> CreateGiftCode([FromBody] CreateGiftCodeRequest request)
        {
            var (success, error) = await _service.CreateGiftCodeAsync(request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return StatusCode(201, success);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<GiftCodeDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 409)]
        public async Task<IActionResult> UpdateGiftCode(Guid id, [FromBody] UpdateGiftCodeRequest request)
        {
            var (success, error) = await _service.UpdateGiftCodeAsync(id, request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<GiftCodeIdDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> DeleteGiftCode(Guid id)
        {
            var (success, error) = await _service.DeleteGiftCodeAsync(id);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(ApiResponse<ToggleGiftCodeActiveResponse>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> ToggleActive(Guid id, [FromBody] ToggleGiftCodeActiveRequest request)
        {
            var (success, error) = await _service.ToggleGiftCodeActiveAsync(id, request.IsActive);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }
    }
}
