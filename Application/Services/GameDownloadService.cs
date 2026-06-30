using System.Text.Json;
using Application.DTOs.GameDownload;
using Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Application.Services
{
    public class GameDownloadService : IGameDownloadService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private const int MaxDownloadsPerHour = 5;
        private const int RateLimitTtlSeconds = 3600;
        private const int TokenTtlSeconds = 300;
        private const string RateLimitKeyPrefix = "download_limit:";
        private const string TokenKeyPrefix = "download_token:";

        private readonly IDistributedCache _cache;
        private readonly IConfiguration _configuration;
        private readonly ILogger<GameDownloadService> _logger;

        public GameDownloadService(
            IDistributedCache cache,
            IConfiguration configuration,
            ILogger<GameDownloadService> logger)
        {
            _cache = cache;
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<(GameDownloadResponseDto? Response, GameDownloadErrorDto? Error)> IssueDownloadTokenAsync(string clientIp)
        {
            var rateLimitKey = $"{RateLimitKeyPrefix}{clientIp}";
            var fileName = _configuration["GameDownload:FileName"] ?? "ChamFlora_Setup.exe";
            var fileSizeMb = int.TryParse(_configuration["GameDownload:FileSizeMb"], out var size) ? size : 148;

            try
            {
                var rateLimitJson = await _cache.GetStringAsync(rateLimitKey);
                RateLimitRecord record;

                if (string.IsNullOrEmpty(rateLimitJson))
                {
                    record = new RateLimitRecord
                    {
                        Count = 1,
                        ExpiresAt = DateTime.UtcNow.AddSeconds(RateLimitTtlSeconds)
                    };
                }
                else
                {
                    record = JsonSerializer.Deserialize<RateLimitRecord>(rateLimitJson, JsonOptions)
                        ?? new RateLimitRecord { Count = 1, ExpiresAt = DateTime.UtcNow.AddSeconds(RateLimitTtlSeconds) };

                    if (record.Count >= MaxDownloadsPerHour)
                    {
                        _logger.LogWarning("Rate limit exceeded for IP {ClientIp}", clientIp);
                        var retryAfter = (int)Math.Ceiling(Math.Max(1, (record.ExpiresAt - DateTime.UtcNow).TotalSeconds));
                        return (null, new GameDownloadErrorDto
                        {
                            Error = "Rate limit exceeded",
                            Message = "Bạn đã vượt quá giới hạn tải xuống cho phép (Tối đa 5 lượt/giờ). Vui lòng thử lại sau.",
                            RetryAfterSeconds = retryAfter
                        });
                    }

                    record.Count++;
                }

                // Preserve fixed window — always use stored ExpiresAt, never reset TTL from now
                await _cache.SetStringAsync(
                    rateLimitKey,
                    JsonSerializer.Serialize(record, JsonOptions),
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpiration = record.ExpiresAt
                    });

                var token = Guid.NewGuid().ToString("N");
                await _cache.SetStringAsync(
                    $"{TokenKeyPrefix}{token}",
                    "1",
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(TokenTtlSeconds)
                    });

                return (new GameDownloadResponseDto
                {
                    DownloadUrl = $"/api/v1/game/download/file?token={token}",
                    ExpiresAt = DateTime.UtcNow.AddSeconds(TokenTtlSeconds),
                    FileName = fileName,
                    FileSizeMb = fileSizeMb
                }, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Redis unavailable, rejecting download request for IP {ClientIp}", clientIp);
                return (null, new GameDownloadErrorDto
                {
                    Error = "Service temporarily unavailable",
                    Message = "Vui lòng thử lại sau."
                });
            }
        }

        public async Task<bool> ValidateAndConsumeTokenAsync(string token)
        {
            var tokenKey = $"{TokenKeyPrefix}{token}";

            try
            {
                var value = await _cache.GetStringAsync(tokenKey);
                if (string.IsNullOrEmpty(value))
                    return false;

                await _cache.RemoveAsync(tokenKey);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token validation failed, Redis may be unavailable");
                return false;
            }
        }

        public string GetFileUrl()
        {
            var url = Environment.GetEnvironmentVariable("GAME_DOWNLOAD_FILE_URL") ?? string.Empty;
            if (string.IsNullOrEmpty(url))
                _logger.LogError("GAME_DOWNLOAD_FILE_URL environment variable not set");
            return url;
        }

        private sealed class RateLimitRecord
        {
            public int Count { get; set; }
            public DateTime ExpiresAt { get; set; }
        }
    }
}
