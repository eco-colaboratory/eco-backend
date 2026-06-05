using System.Text.Json;
using Application.DTOs.Weather;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Caching
{
    public class RedisWeatherCacheService : IWeatherCacheService
    {
        //su dung JsonSerializer tu System.Text.Json de chuyen doi giua WeatherDto va string JSON de luu tru trong Redis,
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            //dung de chuyen doi ten thuoc tinh tu PascalCase trong WeatherDto sang camelCase khi serialize sang JSON, 
            //de giong voi dinh dang mac dinh cua JSON va de tranh loi khi deserialize tu JSON sang WeatherDto
        };

        private readonly IDistributedCache _cache;  
        //dung de truy cap Redis cache thong qua IDistributedCache interface, ma da duoc cau hinh va dang ky trong DI container,
        //de thuc hien cac phep toan doc va ghi du lieu cache

        private readonly ILogger<RedisWeatherCacheService> _logger;//dung de ghi log cac su kien lien quan den cache, nhu loi khi doc va ghi cache,
                                                                   //hay cac su kien quan trong khac

        public RedisWeatherCacheService(IDistributedCache cache, ILogger<RedisWeatherCacheService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        public string GetCacheKey() => WeatherConstants.FixedCacheKey; //tra ve cache key co dinh duoc su dung de luu tru
                                                                       //va truy cap du lieu thoi tiet trong Redis, 
                                                                       //giup dam bao tinh nhat quan va de dang quan ly cache

        public async Task<WeatherDto?> GetAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var json = await _cache.GetStringAsync(GetCacheKey(), cancellationToken);
                if (string.IsNullOrEmpty(json))
                    return null;

                return JsonSerializer.Deserialize<WeatherDto>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Weather cache read failed for key {CacheKey}", GetCacheKey());
                return null;
            }
        }

        public async Task RemoveAsync(CancellationToken cancellationToken = default)
        {
            try { await _cache.RemoveAsync(GetCacheKey(), cancellationToken); }
            catch (Exception ex) { _logger.LogWarning(ex, "Weather cache remove failed"); }
        }

        public async Task SetAsync(WeatherDto dto, TimeSpan ttl, CancellationToken cancellationToken = default)
        {
            try
            {
                var json = JsonSerializer.Serialize(dto, JsonOptions);
                await _cache.SetStringAsync(
                    GetCacheKey(),
                    json,
                    new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = ttl
                    },
                    cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Weather cache write failed for key {CacheKey}", GetCacheKey());
            }
        }
    }
}
