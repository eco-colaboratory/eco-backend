using Application.DTOs.Synergy;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SynergiesController : ControllerBase
    {
        private readonly ISynergyService _synergyService;

        public SynergiesController(ISynergyService synergyService)
        {
            _synergyService = synergyService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<SynergyDto>>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        public async Task<IActionResult> GetSynergies([FromQuery] SynergyQueryParameters queryParams)
        {
            var (successResponse, errorResponse) = await _synergyService.GetSynergiesAsync(queryParams);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<SynergyDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 500)]
        public async Task<IActionResult> AddSynergy([FromBody] AddSynergyRequest request)
        {
            var (successResponse, errorResponse) = await _synergyService.AddSynergyAsync(request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    }
}
