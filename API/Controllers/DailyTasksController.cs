using Application.DTOs.DailyTask;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/daily-tasks")]
    [Authorize(Roles = Constant.Roles.Player)]
    public class DailyTasksController : ControllerBase
    {
        private readonly IDailyTaskService _service;

        public DailyTasksController(IDailyTaskService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(200)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> GetDailyTasks()
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var response = await _service.GetTasksAsync(userId);
            return Ok(response);
        }

        [HttpPost("{taskId}/claim")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        [ProducesResponseType(409)]
        public async Task<IActionResult> ClaimTask(string taskId)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            if (!Guid.TryParse(taskId, out var taskGuid))
                return BadRequest(ApiError.Create(400, "Invalid task ID format"));

            var (success, error) = await _service.ClaimTaskAsync(userId, taskGuid);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }

        [HttpPost("online-heartbeat")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(401)]
        public async Task<IActionResult> RecordOnlineTime([FromBody] OnlineHeartbeatRequest request)
        {
            var userId = User.FindFirst("id")?.Value;
            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized(ApiError.Create(401, Constant.Error.InvalidUserId));

            var (success, error) = await _service.RecordOnlineTimeAsync(userId, request.Minutes);
            if (error != null)
                return StatusCode(error.Code ?? 400, error);
            return Ok(success);
        }
    }
}
