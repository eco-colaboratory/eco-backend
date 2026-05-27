# Plan: API thời tiết OpenWeatherMap (Thủ Dầu Một — tối giản)

**Mode:** `--fast` (refactor trên code đã có)  
**Phạm vi:** `GET /api/weather/current` — public, **một vị trí cố định**, trả **ngày/đêm** + **mưa/nắng**  
**Trạng thái:** ✅ Implemented (Phase 04)

## Session Notes
<!-- Updated by cook automatically — do not edit manually -->

**Last active:** 2026-05-23
**Phase in progress:** complete
**Status:** Phase 04 done — `isDay` / `isRaining`, fixed Thủ Dầu Một URL in .env

### Decisions made this session
- Response: `isDay`, `isRaining` (boolean); Clouds → `isRaining: false`
- Vị trí cố định: Thủ Dầu Một `lat=10.9804`, `lon=106.6519` — nhúng trong `OPENWEATHER_API_URL` (.env)
- Bỏ query `city` / `lat` / `lon` / `units` / `lang` từ client
- Day/Night: `sys.sunrise <= dt < sys.sunset` (UTC); fallback icon `d`/`n`
- Rain: `main` ∈ Rain/Drizzle/Thunderstorm hoặc có `rain`/`snow`; còn lại → Sunny
- Cache Redis: một key `weather:current:thu-dau-mot`

### Next immediate action
- `/ck:cook --fast plans/openweather-weather-api/plan.md` (hoặc chỉ phase-04)

## Phases

- [x] Phase 1: Application (bản đầy đủ — đã cook)
- [x] Phase 2: Redis + docker
- [x] Phase 3: API public + DI
- [x] Phase 4: [Thu gọn response + fixed location](./phase-04-simplify-fixed-location.md)

---

## Scope Challenge

```
Exists?     → Weather API + Redis đã implement; cần refactor contract.
Minimum?    → Đổi DTO, bỏ query, map 2 field từ OWM sys + weather.
Complexity? → Fast — ~8 files, logic map rõ ràng.
Mode:       Fast
Test:       default (build + manual)
```

**Spec Quality Check:** PASS — yêu cầu đo lường được (2 enum, 1 URL cố định).

---

## Mục tiêu

Game/client gọi một endpoint public, biết **đang ngày hay đêm** và **đang mưa hay nắng** tại **Thủ Dầu Một**, không cần gửi tọa độ.

---

## Kiến trúc (sau Phase 04)

```mermaid
sequenceDiagram
    participant Client
    participant API as GET /api/weather/current
    participant Svc as WeatherService
    participant Redis
    participant OWM as OWM Thủ Dầu Một

    Client->>API: (no query)
    API->>Svc: GetCurrentWeatherAsync()
    Svc->>Redis: GET weather:current:thu-dau-mot
    alt hit
        Redis-->>Client: Day/Night, Rain/Sunny
    else miss
        Svc->>OWM: env URL + appid
        OWM-->>Svc: dt, sys, weather
        Svc->>Svc: Map timeOfDay, condition
        Svc->>Redis: SETEX
        Svc-->>Client: 200
    end
```

---

## Biến môi trường

| Biến | Ví dụ |
|------|--------|
| `OPENWEATHER_API_URL` | `https://api.openweathermap.org/data/2.5/weather?lat=10.9804&lon=106.6519&units=metric` |
| `OPENWEATHER_API_KEY` | key từ OpenWeatherMap |
| `REDIS_CONNECTION_STRING` | `localhost:6379` |
| `WEATHER_CACHE_TTL_SECONDS` | `600` (optional) |

Service gọi: `{OPENWEATHER_API_URL}&appid={OPENWEATHER_API_KEY}`

---

## API contract

### `GET /api/weather/current`

- **Auth:** Public  
- **Query:** không  
- **Success:** `ApiResponse<WeatherSummaryDto>`

```json
{
  "timeOfDay": "Day",
  "condition": "Sunny"
}
```

| Giá trị `timeOfDay` | Ý nghĩa |
|---------------------|---------|
| `Day` | Ban ngày |
| `Night` | Ban đêm |

| Giá trị `condition` | Ý nghĩa |
|---------------------|---------|
| `Rain` | Đang mưa (hoặc mưa rào/sấm) |
| `Sunny` | Không mưa (kể cả có mây) |

---

## Logic map (OWM → DTO)

Chi tiết: [phase-04-simplify-fixed-location.md](./phase-04-simplify-fixed-location.md)

---

## Cache

- Key: `weather:current:thu-dau-mot` (+ prefix `eco:` từ `InstanceName`)
- Value: JSON `WeatherSummaryDto`
- TTL: `WEATHER_CACHE_TTL_SECONDS`

---

## Test plan (Phase 04)

1. `.env` với URL Thủ Dầu Một + API key hợp lệ.  
2. `GET /api/weather/current` → `200`, body chỉ 2 field.  
3. Không gửi query vẫn đúng vị trí (so khớp tên/thời gian với OWM trực tiếp nếu cần).  
4. `dotnet build` pass.

---

## Out of scope

- Đa thành phố / query location  
- Nhiệt độ, độ ẩm, icon, mô tả text  
- ApiConfig DB (vẫn sau này)

---

## Lịch sử

| Phiên bản | Nội dung |
|-----------|---------|
| v1 | Full `WeatherDto`, query lat/lon/city, Redis đa key |
| v2 | `WeatherSummaryDto`, fixed Thủ Dầu Một, 2 field (Phase 04) |
