using Application.DTOs.Shop;
using Application.Helpers;
using Application.Interfaces;
using Domain.Repositories;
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
        private readonly IUnitOfWork _unitOfWork;

        public AdminInventoryController(IInventoryService inventoryService, IUnitOfWork unitOfWork)
        {
            _inventoryService = inventoryService;
            _unitOfWork = unitOfWork;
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

        [HttpPatch("items/{itemId}/toggle-active")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> ToggleItemActive(string itemId)
        {
            if (!Guid.TryParse(itemId, out var guid))
                return BadRequest(ApiError.Create(400, Constant.Error.InvalidItemId));

            var item = await _unitOfWork.Items.GetByIdAsync(guid);
            if (item == null || item.IsDeleted)
                return NotFound(ApiError.Create(404, Constant.Error.ItemNotFound));

            item.IsActive = !item.IsActive;
            _unitOfWork.Items.Update(item);
            await _unitOfWork.CommitAsync();

            return Ok(ApiResponse<object>.Create(new { isActive = item.IsActive }, Constant.Success.ItemToggled));
        }

        [HttpPatch("flowtemplates/{templateId}/toggle-active")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> ToggleTemplateActive(string templateId)
        {
            if (!Guid.TryParse(templateId, out var guid))
                return BadRequest(ApiError.Create(400, Constant.Error.InvalidFlowerTemplateId));

            var template = await _unitOfWork.FlowerTemplates.GetByIdAsync(guid);
            if (template == null || template.IsDeleted)
                return NotFound(ApiError.Create(404, Constant.Error.FlowerTemplateNotFound));

            template.IsActive = !template.IsActive;
            _unitOfWork.FlowerTemplates.Update(template);
            await _unitOfWork.CommitAsync();

            return Ok(ApiResponse<object>.Create(new { isActive = template.IsActive }, Constant.Success.ItemToggled));
        }
    }
}
