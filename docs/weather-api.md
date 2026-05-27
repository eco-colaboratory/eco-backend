# Weather API (OpenWeatherMap — Thủ Dầu Một)

Luồng hoạt động chi tiết (sequence, map logic, lỗi): **[weather-api-flow.md](./weather-api-flow.md)**.

## Endpoint

`GET /api/weather/current` — **public** (no JWT), **no query parameters**.

Location is fixed in `OPENWEATHER_API_URL` (Thủ Dầu Một: `lat=10.9804`, `lon=106.6519`).

### Response

| Field | Type | Meaning |
|-------|------|---------|
| `isDay` | `bool` | `true` = daytime, `false` = nighttime |
| `isRaining` | `bool` | `true` = rain/drizzle/thunderstorm or precipitation; `false` = not raining (cloudy counts as not raining) |

Example:

```json
{
  "isSuccess": true,
  "message": "Lấy thông tin thời tiết thành công.",
  "data": {
    "isDay": true,
    "isRaining": false
  },
  "metaData": null
}
```

### Mapping rules

- **isDay:** `sys.sunrise <= dt < sys.sunset` (UTC). If `sys` is missing, fallback to weather icon suffix `d` / `n`.
- **isRaining:** `weather.main` is `Rain`, `Drizzle`, or `Thunderstorm`, or `rain`/`snow` volume &gt; 0. Otherwise `false` (including `Clouds`).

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
