# Phase 01: Application layer

**Mục tiêu:** DTO, cấu hình từ env, `WeatherService` (HTTP + cache orchestration).

---

## 1. `OpenWeatherSettings`

**File:** `Application/Configuration/OpenWeatherSettings.cs`

```csharp
public class OpenWeatherSettings
{
    public const string SectionName = "OpenWeather"; // optional; bind từ env trong Program

    public string ApiUrl { get; set; } = string.Empty;   // OPENWEATHER_API_URL
    public string ApiKey { get; set; } = string.Empty;   // OPENWEATHER_API_KEY
    public int CacheTtlSeconds { get; set; } = 600;      // WEATHER_CACHE_TTL_SECONDS
}
```

**Helper đọc env** (pattern giống `JwtHelper`):

**File:** `Application/Helpers/OpenWeatherEnv.cs`

```csharp
public static class OpenWeatherEnv
{
    public static string ApiUrl => Environment.GetEnvironmentVariable("OPENWEATHER_API_URL") ?? "";
    public static string ApiKey => Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY") ?? "";
    public static int CacheTtlSeconds =>
        int.TryParse(Environment.GetEnvironmentVariable("WEATHER_CACHE_TTL_SECONDS"), out var s) && s > 0
            ? s : 600;
    public static bool IsConfigured =>
        !string.IsNullOrWhiteSpace(ApiUrl) && !string.IsNullOrWhiteSpace(ApiKey);
}
```

Hoặc bind `IOptions<OpenWeatherSettings>` trong `Program.cs` từ env — chọn một pattern, nhất quán với project.

---

## 2. `WeatherConstants`

```csharp
public const string DefaultUnits = "metric";
public const string DefaultLang = "vi";
public const string CacheKeyPrefix = "weather:current:";
```

---

## 3. `Constant.cs` messages

| Key | Message |
|-----|---------|
| `Success.WeatherRetrieved` | Lấy thông tin thời tiết thành công. |
| `Error.OpenWeatherNotConfigured` | Dịch vụ thời tiết chưa được cấu hình. |
| `Error.WeatherLocationRequired` | Phải cung cấp lat/lon hoặc city. |
| `Error.WeatherLocationConflict` | Chỉ được dùng lat/lon hoặc city, không dùng cả hai. |
| `Error.OpenWeatherRequestFailed` | Không thể lấy dữ liệu thời tiết từ dịch vụ bên ngoài. |
| `Validation.LatitudeOutOfRange` | lat phải từ -90 đến 90. |
| `Validation.LongitudeOutOfRange` | lon phải từ -180 đến 180. |

*(Bỏ `OpenWeatherConfigNotFound` — thay bằng `OpenWeatherNotConfigured` → 503.)*

---

## 4. DTOs

- `GetWeatherQuery.cs`
- `WeatherDto.cs`
- `OpenWeatherApiResponse.cs` — map JSON OWM

---

## 5. `IWeatherCacheService`

```csharp
Task<WeatherDto?> GetAsync(string cacheKey, CancellationToken ct = default);
Task SetAsync(string cacheKey, WeatherDto dto, TimeSpan ttl, CancellationToken ct = default);
string BuildCacheKey(GetWeatherQuery query);
```

Implementation ở Phase 02 (`Infrastructure`).

---

## 6. `WeatherService`

**Inject:** `IHttpClientFactory`, `IWeatherCacheService`, `IOptions<OpenWeatherSettings>` hoặc đọc `OpenWeatherEnv`.

**Flow:**

1. Nếu `!IsConfigured` → `503` `OpenWeatherNotConfigured`.
2. `cacheKey = _cache.BuildCacheKey(query)`.
3. `cached = await _cache.GetAsync(cacheKey)` → nếu có → return success (cùng message).
4. Build OWM URL: `{ApiUrl}?...&appid={ApiKey}` (ApiUrl đã là full path tới `/weather`).
5. `HttpClient` named `"OpenWeather"`.
6. Map response → `WeatherDto`.
7. `await _cache.SetAsync(cacheKey, dto, TimeSpan.FromSeconds(ttl))` — swallow cache errors.
8. Return `ApiResponse<WeatherDto>`.

**Không** gọi `IUnitOfWork` / `ApiConfig`.

---

## Checklist

- [ ] DTO + OWM map model
- [ ] Cache key builder (lat/lon vs city)
- [ ] Service không leak apiKey
- [ ] 503 khi env thiếu
