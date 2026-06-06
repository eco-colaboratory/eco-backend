using Application.DTOs.Weather;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Domain.Enums;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly IWeatherCacheService _weatherCacheService;

        public WeatherController(IWeatherService weatherService, IWeatherCacheService weatherCacheService)
        {
            _weatherService = weatherService;
            _weatherCacheService = weatherCacheService;
        }

        [HttpGet("current")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(ApiResponse<WeatherDto>), 200)]
        [ProducesResponseType(typeof(ApiError), 502)]
        [ProducesResponseType(typeof(ApiError), 503)]
        [ProducesResponseType(typeof(ApiError), 504)]
        public async Task<IActionResult> GetCurrentWeather()
        {
            var (successResponse, errorResponse) = await _weatherService.GetCurrentWeatherAsync();
            if (errorResponse != null)
                return StatusCode(errorResponse.Code ?? 400, errorResponse);

            return Ok(successResponse);
        }

        [HttpDelete("cache")]
        [Authorize(Roles = "Admin,SuperAdmin")]
        public async Task<IActionResult> ClearCache()
        {
            await _weatherCacheService.RemoveAsync();
            return Ok(new { message = "Weather cache cleared." });
        }
    }
}
