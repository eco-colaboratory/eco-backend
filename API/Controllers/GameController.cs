using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class GameController : ControllerBase
    {
        private readonly IGameDownloadService _gameDownloadService;
        private readonly ILogger<GameController> _logger;

        public GameController(IGameDownloadService gameDownloadService, ILogger<GameController> logger)
        {
            _gameDownloadService = gameDownloadService;
            _logger = logger;
        }

        [HttpGet("download")]
        public async Task<IActionResult> IssueDownloadToken()
        {
            var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";
            _logger.LogInformation("Download token requested from IP {ClientIp}", clientIp);

            var (response, error) = await _gameDownloadService.IssueDownloadTokenAsync(clientIp);

            if (error != null)
            {
                var retryAfter = error.RetryAfterSeconds ?? 3600;
                Response.Headers.Append("Retry-After", retryAfter.ToString());
                return StatusCode(StatusCodes.Status429TooManyRequests, new
                {
                    isSuccess = false,
                    error = error.Error,
                    message = error.Message,
                    retryAfterSeconds = retryAfter
                });
            }

            return Ok(new
            {
                isSuccess = true,
                downloadUrl = response!.DownloadUrl,
                expiresAt = response.ExpiresAt.ToString("O"),
                fileName = response.FileName,
                fileSizeMb = response.FileSizeMb
            });
        }

        [HttpGet("download/file")]
        public async Task<IActionResult> DownloadFile([FromQuery] string? token)
        {
            if (string.IsNullOrWhiteSpace(token) || token.Length != 32)
            {
                return NotFound(new
                {
                    isSuccess = false,
                    error = "Invalid or expired token",
                    message = "Token không hợp lệ hoặc đã hết hạn. Vui lòng yêu cầu link tải mới."
                });
            }

            var isValid = await _gameDownloadService.ValidateAndConsumeTokenAsync(token);
            if (!isValid)
            {
                _logger.LogWarning("Invalid or expired token validation attempt");
                return NotFound(new
                {
                    isSuccess = false,
                    error = "Invalid or expired token",
                    message = "Token không hợp lệ hoặc đã hết hạn. Vui lòng yêu cầu link tải mới."
                });
            }

            var fileUrl = _gameDownloadService.GetFileUrl();
            if (string.IsNullOrEmpty(fileUrl))
            {
                _logger.LogError("GAME_DOWNLOAD_FILE_URL not configured");
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    isSuccess = false,
                    error = "Download service unavailable"
                });
            }

            _logger.LogInformation("Valid token consumed, redirecting to file");
            return Redirect(fileUrl);
        }
    }
}
