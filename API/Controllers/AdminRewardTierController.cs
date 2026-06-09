using Application.DTOs.FocusSession;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/admin/focus-rewards/tiers")]
    [Authorize(Roles = $"{Constant.Roles.Admin},{Constant.Roles.SuperAdmin}")]
    public class AdminRewardTierController : ControllerBase
    {
        private readonly IRewardTierConfigService _service;

        public AdminRewardTierController(IRewardTierConfigService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<RewardTierConfigDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var tiers = await _service.GetAllAsync();
            return Ok(ApiResponse<List<RewardTierConfigDto>>.Create(tiers));
        }

        [HttpPatch("{id}")]
        [ProducesResponseType(typeof(ApiResponse<RewardTierConfigDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateRewardTierRequest request)
        {
            var (success, error) = await _service.UpdateAsync(id, request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
