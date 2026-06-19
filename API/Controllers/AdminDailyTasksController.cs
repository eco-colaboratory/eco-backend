using Application.DTOs.DailyTask;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/admin/daily-tasks")]
    [Authorize(Roles = $"{Constant.Roles.Admin},{Constant.Roles.SuperAdmin}")]
    public class AdminDailyTasksController : ControllerBase
    {
        private readonly IDailyTaskService _service;

        public AdminDailyTasksController(IDailyTaskService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<List<DailyTaskAdminDto>>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var response = await _service.GetAdminTaskListAsync();
            return Ok(response);
        }

        [HttpPatch("{id}/config")]
        [ProducesResponseType(typeof(ApiResponse<DailyTaskAdminDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 400)]
        [ProducesResponseType(typeof(ApiError), 404)]
        public async Task<IActionResult> UpdateConfig(Guid id, [FromBody] UpdateDailyTaskConfigRequest request)
        {
            var (success, error) = await _service.UpdateTaskConfigAsync(id, request);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
