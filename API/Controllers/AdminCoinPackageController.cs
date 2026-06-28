using Application.DTOs.Payment;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/admin/coin-packages")]
    [ApiController]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public class AdminCoinPackageController : ControllerBase
    {
        private readonly IAdminCoinPackageService _service;

        public AdminCoinPackageController(IAdminCoinPackageService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<AdminCoinPackageDto>>), 200)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> GetAll()
        {
            var (success, error) = await _service.GetAllAsync();
            if (error != null) return StatusCode(error.Code ?? 500, error);
            return Ok(success);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<AdminCoinPackageDto>), 201)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> Create([FromBody] CreateCoinPackageRequest request)
        {
            var (success, error) = await _service.CreateAsync(request.PriceVnd, request.CoinAmount);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return StatusCode(201, success);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ApiResponse<AdminCoinPackageDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateCoinPackageRequest request)
        {
            var (success, error) = await _service.UpdateAsync(id, request.PriceVnd, request.CoinAmount);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpPatch("{id}/status")]
        [ProducesResponseType(typeof(ApiResponse<AdminCoinPackageDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateCoinPackageStatusRequest request)
        {
            var (success, error) = await _service.UpdateStatusAsync(id, request.IsActive);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(ApiResponse<bool>), 200)]
        [ProducesResponseType(typeof(ApiError), 404)]
        [ProducesResponseType(403)]
        public async Task<IActionResult> Delete(Guid id)
        {
            var (success, error) = await _service.DeleteAsync(id);
            if (error != null) return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
