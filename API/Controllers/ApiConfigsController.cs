using Application.DTOs.ApiConfig;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class ApiConfigsController : ControllerBase
    {
        private readonly IApiConfigService _apiConfigService;

        public ApiConfigsController(IApiConfigService apiConfigService)
        {
            _apiConfigService = apiConfigService;
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<ApiConfigDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AddApiConfig([FromBody] AddApiConfigRequest request)
        {
            var (successResponse, errorResponse) = await _apiConfigService.AddApiConfigAsync(request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    }
}
