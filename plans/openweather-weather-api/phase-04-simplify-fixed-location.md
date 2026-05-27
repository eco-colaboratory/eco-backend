# Phase 04: Response tối giản + vị trí cố định Thủ Dầu Một

**Phụ thuộc:** Phase 01–03 đã implement  
**Loại:** Refactor contract (breaking change `WeatherDto`)  
**Mode cook gợi ý:** `--fast` (chỉ sửa vài file, không đổi Redis/docker)

---

## Mục tiêu

1. Client chỉ nhận **2 thông tin**: ngày/đêm, mưa/nắng.  
2. Backend chỉ gọi OWM cho **một điểm cố định** (Thủ Dầu Một) — không nhận `lat`/`lon`/`city` từ client.  
3. URL OWM cấu hình qua `.env` (user đã có URL mẫu).

---

## API contract (mới)

### `GET /api/weather/current`

| | |
|---|---|
| Auth | Public `[AllowAnonymous]` |
| Query | **Không có** — vị trí cố định trong `.env` |
| Success | `200` + `ApiResponse<WeatherSummaryDto>` |

### `WeatherDto`

| Field | Type | Mô tả |
|-------|------|--------|
| `isDay` | `bool` | `true` = ban ngày, `false` = ban đêm |
| `isRaining` | `bool` | `true` = mưa; `false` = không mưa (Clouds → `false`) |

**Ví dụ response:**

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

---

## Cấu hình `.env`

```env
# URL đã gồm lat, lon, units — CHỈ thiếu appid (service nối &appid=KEY)
OPENWEATHER_API_URL=https://api.openweathermap.org/data/2.5/weather?lat=10.9804&lon=106.6519&units=metric
OPENWEATHER_API_KEY=your_key
REDIS_CONNECTION_STRING=localhost:6379
WEATHER_CACHE_TTL_SECONDS=600
```

**Build URL trong service:**

```csharp
var url = $"{apiUrl.TrimEnd('&')}&appid={Uri.EscapeDataString(apiKey)}";
```

Nếu `OPENWEATHER_API_URL` đã có `appid` (không khuyến nghị) — chỉ dùng khi dev; production: tách key.

---

## Nguồn dữ liệu OWM (Current Weather)

Tham chiếu response thực tế Thủ Dầu Một ([OWM sample](https://api.openweathermap.org/data/2.5/weather?lat=10.9804&lon=106.6519&units=metric)):

```json
{
  "weather": [{ "main": "Clouds", "icon": "03d" }],
  "dt": 1779853659,
  "sys": { "sunrise": 1779834584, "sunset": 1779880296 }
}
```

### Map `timeOfDay` (Day / Night)

**Ưu tiên:** so sánh Unix UTC (theo [OWM `sys`](https://openweathermap.org/current)):

```
Day   nếu sys.sunrise <= dt < sys.sunset
Night nếu ngược lại
```

**Fallback** (thiếu `sys.sunrise`/`sys.sunset`): `weather[0].icon` kết thúc `d` → Day, `n` → Night.

### Map `condition` (Rain / Sunny)

| Rain (`condition = Rain`) | Sunny (`condition = Sunny`) |
|---------------------------|-----------------------------|
| `weather[0].main` ∈ `Rain`, `Drizzle`, `Thunderstorm` | Mọi trường hợp còn lại |
| HOẶC JSON có object `rain` / `snow` với lượng > 0 | Ví dụ: `Clouds`, `Clear`, `Mist` → **Sunny** (không mưa) |

> **Lưu ý game design:** trời nhiều mây vẫn là **Sunny** (không mưa). Nếu sau này cần “u ám” riêng, mở rộng enum.

---

## Cache Redis

| Cũ | Mới |
|----|-----|
| Key theo lat/lon/city/units/lang | **Một key cố định** `weather:current:thu-dau-mot` |

`IWeatherCacheService`: bỏ `BuildCacheKey(GetWeatherQuery)` → constant hoặc `GetFixedLocationCacheKey()`.

---

## Files sửa / xóa

| Action | File |
|--------|------|
| **Đổi tên / thay** | `WeatherDto` → `WeatherSummaryDto` (2 field) |
| **Sửa** | `OpenWeatherApiResponse.cs` — thêm `sys`, `rain` optional; bỏ field không dùng |
| **Sửa** | `WeatherService.cs` — URL cố định, map Day/Night + Rain/Sunny, bỏ query |
| **Sửa** | `IWeatherService` — `GetCurrentWeatherAsync()` không tham số |
| **Sửa** | `IWeatherCacheService` + `RedisWeatherCacheService` — key cố định |
| **Sửa** | `WeatherController` — bỏ `[FromQuery]`, action không params |
| **Xóa** | `GetWeatherQuery.cs`, `GetWeatherQueryValidator.cs` |
| **Sửa** | `Program.cs` — bỏ đăng ký `GetWeatherQueryValidator` |
| **Sửa** | `API/.env.example`, `docs/weather-api.md` |
| **Sửa** | `WeatherConstants.cs` — lat/lon constants (document), `FixedCacheKey` |

---

## Checklist

- [ ] `GET /api/weather/current` không query → `200` với `timeOfDay` + `condition`
- [ ] URL OWM đúng Thủ Dầu Một từ `.env`
- [ ] Sample Clouds + `03d` + dt giữa sunrise/sunset → `Day`, `Sunny`
- [ ] `weather.main = Rain` → `Rain`
- [ ] Redis key đơn; cache vẫn hoạt động
- [ ] `dotnet build` pass
