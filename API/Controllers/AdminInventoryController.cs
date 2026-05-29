using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/admin/inventory")]
    [Authorize(Roles = Constant.Roles.SuperAdmin)]
    public class AdminInventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public AdminInventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpPost("grant")]
        [ProducesResponseType(typeof(ApiResponse<ShopReceiptDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 403)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> GrantItem([FromBody] GrantItemRequest request)
        {
            var (successResponse, errorResponse) = await _inventoryService.GrantItemAsync(request);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }
    }
}
