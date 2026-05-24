using Application.DTOs.FlowerTemplate;
using Application.DTOs.User;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    
    [Route("api/[controller]")]
    [ApiController]
    public class FlowerTemplatesController : ControllerBase
    {
        private readonly IFlowerTemplateService _flowerTemplateService;

        public FlowerTemplatesController(IFlowerTemplateService flowerTemplateService)
        {
            _flowerTemplateService = flowerTemplateService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<FlowerTemplateDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetAllFlowerTemplates([FromQuery] FlowerTemplateQueryParameters queryParams)
        {
            var (successResponse, errorResponse) = await _flowerTemplateService.GetAllFlowerTemplatesAsync(queryParams);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ApiResponse<FlowerTemplateDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> GetFlowerTemplateById(string id)
        {
            var (successResponse, errorResponse) = await _flowerTemplateService.GetFlowerTemplateByIdAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }


        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AddFlowerTemplate([FromBody] AddFlowerTemplateRequest request)
        {
            var (successResponse, errorResponse) = await _flowerTemplateService.AddFlowerTemplateAsync(request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<FlowerTemplateDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UpdateFlowerTemplate(string id, [FromBody] UpdateFlowerTemplateRequest request)
        {
            var (successResponse, errorResponse) = await _flowerTemplateService.UpdateFlowerTemplateAsync(id, request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> DeleteFlowerTemplate(string id)
        {
            var (successResponse, errorResponse) = await _flowerTemplateService.DeleteFlowerTemplateAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    }
}
