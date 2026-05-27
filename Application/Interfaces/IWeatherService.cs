using Application.DTOs.Weather;
using Application.Helpers;

namespace Application.Interfaces
{
    public interface IWeatherService
    {
        Task<(ApiResponse<WeatherDto>? Success, ApiError? Error)> GetCurrentWeatherAsync();
    }
}
