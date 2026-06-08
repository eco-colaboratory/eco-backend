# Weather API (OpenWeatherMap — Thủ Dầu Một)

Luồng hoạt động chi tiết (sequence, map logic, lỗi): **[weather-api-flow.md](./weather-api-flow.md)**.

## Endpoint

`GET /api/weather/current` — **public** (no JWT), **no query parameters**.

Location is fixed in `OPENWEATHER_API_URL` (Thủ Dầu Một: `lat=10.9804`, `lon=106.6519`).

### Response

| Field | Type | Meaning |
|-------|------|---------|
| `condition` | `string` | Game weather: `sunny` \| `cloudy` \| `rainy` \| `storm` |
| `sunrise` | `long` | Unix timestamp UTC — sunrise |
| `sunset` | `long` | Unix timestamp UTC — sunset |
| `isDay` | `bool` | Derived: `sunrise <= dt < sunset` |
| `isRaining` | `bool` | Derived: `condition` is `rainy` or `storm` |

Example:

```json
{
  "isSuccess": true,
  "message": "Lấy thông tin thời tiết thành công.",
  "data": {
    "condition": "cloudy",
    "sunrise": 1780871405,
    "sunset": 1780917294,
    "isDay": true,
    "isRaining": false
  },
  "metaData": null
}
```

### OpenWeather → `condition` mapping

| OWM `weather[0].main` | `condition` |
|-----------------------|-------------|
| `Clear` | `sunny` |
| `Clouds` | `cloudy` |
| `Drizzle`, `Rain` | `rainy` |
| `Thunderstorm`, `Squall`, `Tornado` | `storm` |
| `Snow` | `cloudy` (no snow effect in game) |
| `Mist`, `Fog`, `Haze`, `Smoke`, `Dust`, `Sand`, `Ash` | `cloudy` |
| `Clouds` + `rain.1h > 0` | `rainy` |

Reference: [OpenWeather condition codes](https://openweathermap.org/api/weather-conditions).

### Derived field rules

- **isDay:** `sys.sunrise <= dt < sys.sunset` (UTC). Fallback: icon suffix `d` / `n`.
- **isRaining:** `true` when `condition` is `rainy` or `storm`.

## Environment (`API/.env`)

```env
OPENWEATHER_API_URL=https://api.openweathermap.org/data/2.5/weather?lat=10.9804&lon=106.6519&units=metric
OPENWEATHER_API_KEY=your_openweather_api_key
REDIS_CONNECTION_STRING=localhost:6379
WEATHER_CACHE_TTL_SECONDS=600
```

The service appends `&appid={OPENWEATHER_API_KEY}` to the URL.

## Redis

Single cache key: `weather:current:thu-dau-mot` (with `eco:` instance prefix from `Program.cs`).

After changing mapping logic, clear cache via `DELETE /api/weather/cache` (Admin JWT) or wait for TTL expiry.
