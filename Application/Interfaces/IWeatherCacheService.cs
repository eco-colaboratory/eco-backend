using Application.DTOs.Weather;

namespace Application.Interfaces
{
    public interface IWeatherCacheService
    {
        string GetCacheKey();
        Task<WeatherDto?> GetAsync(CancellationToken cancellationToken = default);
        Task SetAsync(WeatherDto dto, TimeSpan ttl, CancellationToken cancellationToken = default);
        Task RemoveAsync(CancellationToken cancellationToken = default);
    }
}
