using Application.DTOs.Decor;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace API.Controllers
{
    [Authorize(Roles = "Admin,SuperAdmin")]
    [Route("api/[controller]")]
    [ApiController]
    public class DecorsController : ControllerBase
    {
        private readonly IDecorService _decorService;

        public DecorsController(IDecorService decorService)
        {
            _decorService = decorService;
        }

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
    }
}
