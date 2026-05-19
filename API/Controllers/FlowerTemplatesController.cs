using Application.DTOs.FlowerTemplate;
using Application.DTOs.FlowerTemplate;
using Application.DTOs.User;
using Application.Helpers;
using Application.Interfaces;
using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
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
    }
}
