using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class ShopController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public ShopController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPost("buy")]
        [ProducesResponseType(typeof(ApiResponse<ShopReceiptDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 401)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> BuyItem([FromBody] BuyItemRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _inventoryService.BuyItemAsync(userId, request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }
    }
}
