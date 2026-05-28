using Application.DTOs.Inventory;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class InventoryController : ControllerBase
    {
        private readonly IInventoryService _inventoryService;

        public InventoryController(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<InventoryDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 401)]
        public async Task<IActionResult> GetInventory()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (successResponse, errorResponse) = await _inventoryService.GetInventoryAsync(userId);
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }
    }
}
