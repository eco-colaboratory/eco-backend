# Phase 03: API public, DI & verify

**Phụ thuộc:** Phase 01, 02

---

## 1. `GetWeatherQueryValidator`

Giữ rules như plan gốc; messages từ `Constant`.

---

## 2. `WeatherController`

```csharp
[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    [HttpGet("current")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(ApiResponse<WeatherDto>), 200)]
    [ProducesResponseType(typeof(ApiError), 400)]
    [ProducesResponseType(typeof(ApiError), 503)]
    [ProducesResponseType(typeof(ApiError), 502)]
    public async Task<IActionResult> GetCurrentWeather([FromQuery] GetWeatherQuery query)
}
```

**Không** `[Authorize]` trên controller hay action.

---

## 3. `Program.cs` — đầy đủ

```csharp
// OpenWeather options from env
builder.Services.Configure<OpenWeatherSettings>(o =>
{
    o.ApiUrl = OpenWeatherEnv.ApiUrl;
    o.ApiKey = OpenWeatherEnv.ApiKey;
    o.CacheTtlSeconds = OpenWeatherEnv.CacheTtlSeconds;
});

builder.Services.AddHttpClient("OpenWeather", c =>
    c.Timeout = TimeSpan.FromSeconds(10));

builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddTransient<IValidator<GetWeatherQuery>, GetWeatherQueryValidator>();
// + Redis từ phase 02
```

Startup validation (khuyến nghị):

```csharp
if (!OpenWeatherEnv.IsConfigured)
    Console.WriteLine("WARNING: OPENWEATHER_API_URL or OPENWEATHER_API_KEY missing.");
```

Hoặc `throw` ở Development để dev nhận sớm.

---

## 4. Verify

```bash
dotnet build eco-backend.sln
docker compose up -d redis   # hoặc full stack
```

| Test | Kỳ vọng |
|------|---------|
| `GET /api/weather/current?city=Hanoi` no auth | `200` |
| Lần 2 cùng query | `200` + key trong Redis |
| Missing location | `400` |
| Missing env OWM | `503` |
| Swagger | Endpoint không yêu cầu lock (AllowAnonymous) |

---

## Checklist

- [ ] Public endpoint
- [ ] All DI registered
- [ ] Build pass
- [ ] Manual OWM + Redis test
