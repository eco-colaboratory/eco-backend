using System.Net;
using System.Text.Json;
using Application.Configuration;
using Application.DTOs.Weather;
using Application.Helpers;
using Application.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Application.Services
{
    public class WeatherService : IWeatherService
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true //dung de khong phan biet chu hoa chu thuong khi mapping json response
                                               //tu openweather sang dto cua chung ta
        };

        private readonly IHttpClientFactory _httpClientFactory; //dung de tao HttpClient co cau hinh tu appsettings va DI,
                                                                //thay vi tao moi HttpClient moi lan can thiet
        private readonly IWeatherCacheService _weatherCacheService; //dung de truy cap cache (Redis) de luu tru va lay du lieu thoi tiet,
                                                                    //giam so lan goi API ben ngoai
        private readonly OpenWeatherSettings _settings; //dung de lay cau hinh tu appsettings hoac bien moi truong,
                                                        //nhu API url, API key, va TTL cache
        private readonly ILogger<WeatherService> _logger; //dung de ghi log cac su kien lien quan den thoi tiet, nhu loi khi goi API ben ngoai,
                                                          //loi khi phan tich du lieu, hay cac su kien quan trong khac

        public WeatherService(
            IHttpClientFactory httpClientFactory,
            IWeatherCacheService weatherCacheService,
            IOptions<OpenWeatherSettings> settings,
            ILogger<WeatherService> logger)
        {
            _httpClientFactory = httpClientFactory;
            _weatherCacheService = weatherCacheService;
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<(ApiResponse<WeatherDto>? Success, ApiError? Error)> GetCurrentWeatherAsync()
        {
            //Truoc khi goi API ben ngoai, chung ta se kiem tra xem cac cau hinh can thiet da duoc thiet lap chua,
            //if (!OpenWeatherEnv.IsConfigured)
            //    return (null, ApiError.Create(503, Constant.Error.OpenWeatherNotConfigured));

            if(string.IsNullOrWhiteSpace(_settings.ApiUrl) || string.IsNullOrWhiteSpace(_settings.ApiKey))
                return (null, ApiError.Create(503, Constant.Error.OpenWeatherNotConfigured));

            //Sau do, chung ta se thu nghiem lay du lieu thoi tiet tu cache truoc, neu co va chua het han thi tra ve ngay,
            var cached = await _weatherCacheService.GetAsync();
            if (cached != null)
                return (ApiResponse<WeatherDto>.Create(cached, Constant.Success.WeatherRetrieved), null);

            //Neu khong co du lieu trong cache, hoac du lieu da het han, chung ta se goi API ben ngoai de lay du lieu moi nhat,
            var requestUrl = BuildRequestUrl();
            var client = _httpClientFactory.CreateClient(WeatherConstants.HttpClientName);

            //Trong qua trinh goi API ben ngoai, chung ta se bat cac loi co the xay ra,
            //nhu het thoi gian cho, loi ket noi, hay loi phan tich du lieu,
            HttpResponseMessage response;
            try
            {
                response = await client.GetAsync(requestUrl);
            }
            catch (TaskCanceledException)
            {
                return (null, ApiError.Create(504, Constant.Exception.RequestTimeout));
            }
            catch (HttpRequestException ex) //loi ket noi, loi DNS, hay cac loi lien quan den HTTP request
            {
                _logger.LogWarning(ex, "OpenWeather HTTP request failed.");
                return (null, ApiError.Create(502, Constant.Error.OpenWeatherRequestFailed));
            }

            if (response.StatusCode == HttpStatusCode.Unauthorized) 
                return (null, ApiError.Create(502, Constant.Error.OpenWeatherRequestFailed));

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("OpenWeather returned status {StatusCode}", (int)response.StatusCode);
                return (null, ApiError.Create(502, Constant.Error.OpenWeatherRequestFailed));
            }

            OpenWeatherApiResponse? payload;
            try
            {
                await using var stream = await response.Content.ReadAsStreamAsync();
                payload = await JsonSerializer.DeserializeAsync<OpenWeatherApiResponse>(stream, JsonOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "OpenWeather response could not be parsed.");
                return (null, ApiError.Create(502, Constant.Error.OpenWeatherRequestFailed));
            }

            if (payload == null)
                return (null, ApiError.Create(502, Constant.Error.OpenWeatherRequestFailed));

            var dto = WeatherHelper.MapToDto(payload);
            var ttl = TimeSpan.FromSeconds(_settings.CacheTtlSeconds > 0 ? _settings.CacheTtlSeconds : 600);

            await _weatherCacheService.SetAsync(dto, ttl);

            return (ApiResponse<WeatherDto>.Create(dto, Constant.Success.WeatherRetrieved), null);
        }

        private string BuildRequestUrl()
        {
            var baseUrl = _settings.ApiUrl.TrimEnd('&', '?', '/'); //dam bao rang url khong ket thuc bang &
                                                                   //hoac ? de tranh loi khi them tham so appid
            //kiem tra xem url da co tham so hay chua de xac
            //dinh xem nen them & hay ?
            var separator = _settings.ApiUrl.Contains('?', StringComparison.Ordinal) ? "&" : "?";
            //them tham so appid (API key) vao url, va su dung Uri.EscapeDataString
            //de dam bao rang API key duoc ma hoa dung cach,
            return $"{baseUrl}{separator}appid={Uri.EscapeDataString(_settings.ApiKey)}";
        }
    }
}
