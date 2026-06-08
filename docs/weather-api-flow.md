# Luồng hoạt động — Weather API

Tài liệu mô tả **end-to-end** cách `GET /api/weather/current` hoạt động: từ request client → cache Redis → OpenWeatherMap → map `isDay` / `isRaining`.

Tham chiếu contract ngắn: [`weather-api.md`](./weather-api.md).

---

## 1. Tổng quan

| Mục | Giá trị |
|-----|---------|
| Endpoint | `GET /api/weather/current` |
| Auth | **Public** (`[AllowAnonymous]`) — không cần JWT |
| Query | **Không có** — vị trí cố định Thủ Dầu Một trong `.env` |
| Response | `isDay` (bool), `isRaining` (bool) |
| Cache | Redis, TTL mặc định 600 giây (10 phút) |
| Nguồn ngoài | [OpenWeatherMap Current Weather API](https://openweathermap.org/current) |

---

## 2. Sơ đồ luồng (sequence)

```mermaid
sequenceDiagram
    participant Client
    participant Pipeline as ASP.NET Pipeline
    participant Ctrl as WeatherController
    participant Svc as WeatherService
    participant Cache as RedisWeatherCacheService
    participant Redis as Redis
    participant OWM as OpenWeatherMap

    Client->>Pipeline: GET /api/weather/current
    Pipeline->>Pipeline: HTTPS, CORS, Rate limit (60/10s)
    Note over Pipeline: Không qua JWT (AllowAnonymous)

    Pipeline->>Ctrl: GetCurrentWeather()
    Ctrl->>Svc: GetCurrentWeatherAsync()

    alt OPENWEATHER_* chưa cấu hình
        Svc-->>Client: 503 ApiError
    end

    Svc->>Cache: GetAsync()
    Cache->>Redis: GET eco:weather:current:thu-dau-mot

    alt Cache hit
        Redis-->>Cache: JSON { isDay, isRaining }
        Cache-->>Svc: WeatherDto
        Svc-->>Client: 200 ApiResponse
    else Cache miss
        Svc->>Svc: BuildRequestUrl() từ .env
        Svc->>OWM: GET .../weather?lat=10.9804&lon=106.6519&units=metric&appid=***
        OWM-->>Svc: JSON (dt, sys, weather, rain/snow...)

        alt OWM lỗi / timeout / JSON lỗi
            Svc-->>Client: 502 hoặc 504 ApiError
        end

        Svc->>Svc: WeatherMapper.MapToDto()
        Svc->>Cache: SetAsync(dto, TTL)
        Cache->>Redis: SETEX
        Svc-->>Client: 200 ApiResponse
    end
```

---

## 3. Pipeline HTTP (thứ tự middleware)

Request đi qua pipeline chung của project (xem `CLAUDE.md`):

```
Request
 → HTTPS Redirection
 → CORS (AllowFrontend)
 → Authentication   ← endpoint weather KHÔNG bắt buộc token
 → Authorization
 → Rate Limiter     ← sliding 60 request / 10 giây
 → WeatherController
 → Response
```

---

## 4. Từng lớp (Clean Architecture)

```mermaid
flowchart TB
    subgraph API
        WC[WeatherController]
    end
    subgraph Application
        IWS[IWeatherService]
        WS[WeatherService]
        WM[WeatherMapper]
        IWCS[IWeatherCacheService]
        DTO[WeatherDto]
    end
    subgraph Infrastructure
        RCS[RedisWeatherCacheService]
    end
    subgraph External
        R[(Redis)]
        OWM[OpenWeatherMap]
    end

    WC --> IWS
    WS --> IWCS
    WS --> WM
    WS --> OWM
    RCS --> R
    WS --> DTO
```

| Lớp | Class | Vai trò |
|-----|-------|---------|
| **API** | `WeatherController` | Nhận HTTP, gọi service, trả `Ok(ApiResponse)` hoặc `StatusCode` + `ApiError` |
| **Application** | `WeatherService` | Điều phối: config → cache → HTTP OWM → map → ghi cache |
| **Application** | `WeatherMapper` | Chuyển JSON OWM → `isDay`, `isRaining` |
| **Application** | `WeatherDto` | Contract trả về client |
| **Infrastructure** | `RedisWeatherCacheService` | Đọc/ghi `IDistributedCache` (StackExchange Redis) |
| **API** | `Program.cs` | Đăng ký Redis, `HttpClient`, DI |

---

## 5. Cấu hình môi trường

File `API/.env` (load bởi `DotNetEnv` lúc startup):

| Biến | Vai trò |
|------|---------|
| `OPENWEATHER_API_URL` | URL đầy đủ tới endpoint weather **đã gồm** `lat`, `lon`, `units` |
| `OPENWEATHER_API_KEY` | API key — service **nối thêm** `&appid=...` |
| `REDIS_CONNECTION_STRING` | Bắt buộc khi startup (thiếu → app không chạy) |
| `WEATHER_CACHE_TTL_SECONDS` | TTL cache (mặc định `600` nếu không set) |

**URL thực tế gọi ra OWM:**

```
{OPENWEATHER_API_URL}&appid={OPENWEATHER_API_KEY}
```

Ví dụ:

```
https://api.openweathermap.org/data/2.5/weather?lat=10.9804&lon=106.6519&units=metric&appid=***
```

> API key **không** ghi log; không trả về client.

---

## 6. Luồng chi tiết trong `WeatherService`

### Bước 1 — Kiểm tra cấu hình

```text
OpenWeatherEnv.IsConfigured?
  = OPENWEATHER_API_URL và OPENWEATHER_API_KEY đều không rỗng
```

- **False** → `503` — `"Dịch vụ thời tiết chưa được cấu hình."`

### Bước 2 — Đọc cache Redis

- Key logic: `weather:current:thu-dau-mot`
- Prefix instance Redis: `eco:` (cấu hình trong `Program.cs`)
- Key thực trên Redis: `eco:weather:current:thu-dau-mot`
- Value: JSON camelCase `{ "isDay": true, "isRaining": false }`

**Cache hit** → trả `200` ngay, **không** gọi OWM.

**Cache lỗi** (Redis down, deserialize fail) → log warning, coi như miss → vẫn gọi OWM (fail-open).

### Bước 3 — Gọi OpenWeatherMap

- `HttpClient` tên `"OpenWeather"`, timeout **10 giây**
- Lỗi mạng / timeout → `504` hoặc `502`
- OWM `401` (key sai) → `502` (message chung, không lộ key)
- HTTP khác không thành công → `502`

### Bước 4 — Parse JSON

Deserialize vào `OpenWeatherApiResponse` (chỉ lấy field cần map):

- `dt`, `sys.sunrise`, `sys.sunset`
- `weather[].main`, `weather[].icon`
- `rain`, `snow` (nếu có)

Parse lỗi → `502`.

### Bước 5 — Map sang `WeatherDto`

Xem mục 7.

### Bước 6 — Ghi cache và trả response

- `SetAsync` với TTL từ `WEATHER_CACHE_TTL_SECONDS` (hoặc 600)
- Ghi cache lỗi → log warning, vẫn trả `200` cho client
- `ApiResponse<WeatherDto>` + message `"Lấy thông tin thời tiết thành công."`

---

## 7. Quy tắc map OWM → `condition` / `isDay` / `isRaining`

### `condition` (sunny / cloudy / rainy / storm)

`WeatherHelper.ResolveCondition()` — thứ tự ưu tiên:

```mermaid
flowchart TD
    A[Payload OWM] --> B{main ∈ Thunderstorm, Squall, Tornado?}
    B -->|Có| ST[condition = storm]
    B -->|Không| C{main = Snow?}
    C -->|Có| CL[condition = cloudy]
    C -->|Không| D{main ∈ Rain, Drizzle hoặc rain.1h/3h > 0?}
    D -->|Có| RN[condition = rainy]
    D -->|Không| E{main = Clear hoặc Clouds?}
    E -->|Clear| SU[condition = sunny]
    E -->|Clouds| CL
    E -->|Khác| CL2[condition = cloudy mặc định]
```

| OWM `main` | `condition` |
|------------|-------------|
| `Clear` | `sunny` |
| `Clouds` | `cloudy` (trừ khi có `rain` volume → `rainy`) |
| `Rain`, `Drizzle` | `rainy` |
| `Thunderstorm`, `Squall`, `Tornado` | `storm` |
| `Snow` | `cloudy` |
| `Mist`, `Fog`, … | `cloudy` |

### `isDay` (ngày / đêm)

```mermaid
flowchart TD
    A[Payload OWM] --> B{sys.sunrise và sys.sunset > 0?}
    B -->|Có| C["isDay = sunrise <= dt < sunset"]
    B -->|Không| D{icon kết thúc 'd'?}
    D -->|Có| E[isDay = true]
    D -->|Không 'n'| F[isDay = false]
    D -->|Không có icon| G[isDay = true mặc định]
```

- `dt`, `sunrise`, `sunset` là **Unix timestamp UTC** (theo tài liệu OWM).

### `isRaining` (derived)

`isRaining = (condition == "rainy" || condition == "storm")` — luôn đồng bộ với `condition`, không tính riêng từ snow volume.

| `condition` | `isRaining` |
|-------------|-------------|
| `sunny`, `cloudy` | `false` |
| `rainy`, `storm` | `true` |

---

## 8. Ví dụ thực tế (Thủ Dầu Một)

Response OWM (rút gọn):

```json
{
  "weather": [{ "main": "Clouds", "icon": "03d" }],
  "dt": 1779853659,
  "sys": { "sunrise": 1779834584, "sunset": 1779880296 }
}
```

| Bước | Kết quả |
|------|---------|
| `1780871405 <= dt < 1780917294` | `isDay = true` |
| `main = Clouds` | `condition = cloudy`, `isRaining = false` |

API trả về:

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

---

## 9. Mã lỗi HTTP

| Code | Khi nào | Message (VI) |
|------|---------|----------------|
| `200` | Thành công | Lấy thông tin thời tiết thành công. |
| `502` | OWM lỗi, key sai, JSON hỏng, HTTP fail | Không thể lấy dữ liệu thời tiết từ dịch vụ bên ngoài. |
| `503` | Thiếu `OPENWEATHER_API_URL` hoặc `OPENWEATHER_API_KEY` | Dịch vụ thời tiết chưa được cấu hình. |
| `504` | HttpClient timeout | Thao tác đã bị hủy hoặc hết thời gian chờ. |
| `429` | Vượt rate limit global | (ASP.NET Rate Limiter) |

---

## 10. Khởi chạy & phụ thuộc

```mermaid
flowchart LR
    subgraph Docker Compose
        API[backendservice]
        DB[(PostgreSQL)]
        RD[(Redis)]
    end
  API --> DB
  API --> RD
  API --> OWM[OpenWeatherMap Internet]
```

1. `REDIS_CONNECTION_STRING` phải có trong `.env`.
2. Redis chạy (`docker compose up -d redis` hoặc local).
3. `OPENWEATHER_*` đúng URL Thủ Dầu Một + API key hợp lệ.
4. `dotnet run --project API` hoặc chạy qua Docker Compose.

---

## 11. File liên quan trong codebase

| File | Mô tả |
|------|--------|
| `API/Controllers/WeatherController.cs` | Endpoint HTTP |
| `Application/Services/WeatherService.cs` | Luồng nghiệp vụ chính |
| `Application/Helpers/WeatherMapper.cs` | Logic `isDay` / `isRaining` |
| `Application/DTOs/Weather/WeatherDto.cs` | DTO response |
| `Application/DTOs/Weather/OpenWeatherApiResponse.cs` | Model deserialize OWM |
| `Infrastructure/Caching/RedisWeatherCacheService.cs` | Redis get/set |
| `Application/Helpers/OpenWeatherEnv.cs` | Đọc biến môi trường |
| `API/Program.cs` | Redis, HttpClient, DI |
| `docker-compose.yml` | Service `redis` |

---

## 12. Mở rộng sau này (chưa làm)

- Đọc cấu hình từ bảng `ApiConfigs` thay vì `.env`
- Nhiều thành phố / query vị trí
- Field bổ sung (nhiệt độ, icon, …)
