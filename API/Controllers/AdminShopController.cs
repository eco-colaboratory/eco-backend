using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/admin/shop")]
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminShopController : ControllerBase
    {
        private readonly IAdminShopService _adminShopService;

        public AdminShopController(IAdminShopService adminShopService)
        {
            _adminShopService = adminShopService;
        }

        [HttpGet("catalog")]
        [ProducesResponseType(typeof(ApiResponse<List<AdminShopCatalogItemDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 500)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> GetCatalog()
        {
            var (success, error) = await _adminShopService.GetCatalogAsync();
            if (error != null)
                return StatusCode(error.Code ?? 500, error);
            return Ok(success);
        }

        [HttpPatch("{prefixedId}/price")]
        [ProducesResponseType(typeof(ApiResponse<AdminShopCatalogItemDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 409)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> UpdatePrice(string prefixedId, [FromBody] UpdateShopItemPriceRequest request)
        {
            var (success, error) = await _adminShopService.UpdatePriceAsync(prefixedId, request.Price);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
