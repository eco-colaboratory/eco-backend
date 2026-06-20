using Application.DTOs.GameTip;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameTipsController : ControllerBase
    {
        private readonly IGameTipService _gameTipService;

        public GameTipsController(IGameTipService gameTipService)
        {
            _gameTipService = gameTipService;
        }

        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<GameTipDto>>), 200)]
        public async Task<IActionResult> GetAll([FromQuery] GameTipQueryParameters queryParams)
        {
            var (successResponse, errorResponse) = await _gameTipService.GetAllAsync(queryParams);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<GameTipDto>), 200)]
        public async Task<IActionResult> GetById(string id)
        {
            var (successResponse, errorResponse) = await _gameTipService.GetByIdAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<GameTipDto>), 200)]
        public async Task<IActionResult> Add([FromBody] AddGameTipRequest request)
        {
            var (successResponse, errorResponse) = await _gameTipService.AddAsync(request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<GameTipDto>), 200)]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateGameTipRequest request)
        {
            var (successResponse, errorResponse) = await _gameTipService.UpdateAsync(id, request);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        public async Task<IActionResult> Delete(string id)
        {
            var (successResponse, errorResponse) = await _gameTipService.DeleteAsync(id);
            if (errorResponse != null)
            {
                return StatusCode(errorResponse.Code ?? 400, errorResponse);
            }
            return Ok(successResponse);
        }
    }
}
