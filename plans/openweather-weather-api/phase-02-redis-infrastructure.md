# Phase 02: Redis infrastructure

**Mục tiêu:** Đăng ký Redis, implement cache, Docker, `.env.example`.

---

## 1. Packages

**`API/API.csproj`:**

```xml
<PackageReference Include="Microsoft.Extensions.Caching.StackExchangeRedis" Version="8.0.11" />
```

**`Infrastructure/Infrastructure.csproj`:**

```xml
<PackageReference Include="Microsoft.Extensions.Caching.Abstractions" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Logging.Abstractions" Version="8.0.2" />
```

---

## 2. `RedisWeatherCacheService`

**File:** `Infrastructure/Caching/RedisWeatherCacheService.cs`

- Implement `IWeatherCacheService`
- Inject `IDistributedCache`, `ILogger<RedisWeatherCacheService>`
- `GetAsync`: `GetStringAsync` → deserialize `WeatherDto` (`System.Text.Json`)
- `SetAsync`: serialize → `SetStringAsync` với `DistributedCacheEntryOptions.AbsoluteExpirationRelativeToNow`
- `BuildCacheKey`: logic như `plan.md`
- On exception: log + return null (get) / no-op (set) — **không throw**

---

## 3. `Program.cs` (partial — hoàn tất phase 03 nếu gộp)

```csharp
var redisConnection = Environment.GetEnvironmentVariable("REDIS_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(redisConnection))
    throw new InvalidOperationException("REDIS_CONNECTION_STRING is required.");

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = redisConnection;
    options.InstanceName = "eco:"; // optional prefix
});

builder.Services.AddScoped<IWeatherCacheService, RedisWeatherCacheService>();
```

**Lưu ý:** `InstanceName` + key trong service → key thực tế `eco:weather:current:...`

---

## 4. `docker-compose.yml`

Thêm service:

```yaml
  redis:
    image: redis:7-alpine
    container_name: eco_redis
    ports:
      - "6379:6379"
    networks:
      - eco_network
    healthcheck:
      test: ["CMD", "redis-cli", "ping"]
      interval: 10s
      timeout: 3s
      retries: 5
```

`backendservice`:

```yaml
    depends_on:
      eco_db:
        condition: service_healthy
      redis:
        condition: service_healthy
    environment:
      - REDIS_CONNECTION_STRING=redis:6379
```

*(Local không Docker: `REDIS_CONNECTION_STRING=localhost:6379` trong `.env`.)*

---

## 5. `API/.env.example`

```env
# OpenWeatherMap
OPENWEATHER_API_URL=https://api.openweathermap.org/data/2.5/weather
OPENWEATHER_API_KEY=your_openweather_api_key

# Redis
REDIS_CONNECTION_STRING=localhost:6379
WEATHER_CACHE_TTL_SECONDS=600
```

---

## Checklist

- [ ] `RedisWeatherCacheService` serialize/deserialize đúng
- [ ] Redis container + healthcheck
- [ ] `.env.example` documented
- [ ] DI `IWeatherCacheService` registered
