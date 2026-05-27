using Application.DTOs.Weather;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;

        public WeatherController(IWeatherService weatherService)
        {
            _weatherService = weatherService;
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
    }
}
