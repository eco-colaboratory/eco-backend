using Application.DTOs.Decor;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DecorsController : ControllerBase
    {
        private readonly IDecorService _decorService;

        public DecorsController(IDecorService decorService)
        {
            _decorService = decorService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<DecorDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetAllDecors([FromQuery] DecorQueryParameters queryParams)
        {
            var (successResponse, errorResponse) = await _decorService.GetAllDecorsAsync(queryParams);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<DecorDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> GetDecorById(string id)
        {
            var (successResponse, errorResponse) = await _decorService.GetDecorByIdAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    
        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<DecorDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AddDecor([FromBody] AddDecorRequest request)
        {
            var (successResponse, errorResponse) = await _decorService.AddDecorAsync(request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [Authorize(Roles = "Admin,SuperAdmin")]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<DecorDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> UpdateDecor(string id, [FromBody] UpdateDecorRequest request)
        {
            var (successResponse, errorResponse) = await _decorService.UpdateDecorAsync(id, request);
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
        public async Task<IActionResult> DeleteDecor(string id)
        {
            var (successResponse, errorResponse) = await _decorService.DeleteDecorAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    }
}
