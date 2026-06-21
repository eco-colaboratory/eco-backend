using Application.DTOs.GiftCode;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    /// <summary>
    /// Player endpoint for redeeming gift codes. Phase 2 stub for TDD.
    /// </summary>
    [ApiController]
    [Route("api/gift-codes")]
    [Authorize]
    public class GiftCodesController : ControllerBase
    {
        private readonly IGiftCodeService _service;

        public GiftCodesController(IGiftCodeService service)
        {
            _service = service;
        }

        [HttpPost("redeem")]
        [ProducesResponseType(typeof(ApiResponse<GiftCodeRedeemResultDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 409)]
        public async Task<IActionResult> Redeem([FromBody] RedeemCodeRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.RedeemAsync(userId, request.Code);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);

            return Ok(success);
        }
    }
}
