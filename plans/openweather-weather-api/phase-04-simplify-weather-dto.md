# Phase 04: Thu gọn response — ngày/đêm + mưa/nắng

**Phụ thuộc:** Phase 01–03 (đã implement)  
**Mục tiêu:** `WeatherDto` chỉ còn 2 thông tin game cần; map từ OWM, cache Redis vẫn dùng DTO mới.

---

## 1. Response mới

### `WeatherDto` (thay thế hoàn toàn)

| Property | Type | Giá trị | Mô tả |
|----------|------|---------|--------|
| `dayPeriod` | `string` | `Day` \| `Night` | Đang ban ngày hay ban đêm |
| `skyCondition` | `string` | `Rain` \| `Sunny` | Đang mưa hay nắng (không mưa) |

**Ví dụ:**

```json
{
  "isSuccess": true,
  "message": "Lấy thông tin thời tiết thành công.",
  "data": {
    "dayPeriod": "Day",
    "skyCondition": "Sunny"
  }
}
```

**Xóa** khỏi DTO: `cityName`, `latitude`, `longitude`, `temperature`, `feelsLike`, `humidity`, `pressure`, `windSpeed`, `description`, `main`, `icon`, `observedAt`.

---

## 2. Nguồn OWM cần parse thêm

**File:** `OpenWeatherApiResponse.cs` — bổ sung:

```csharp
[JsonPropertyName("sys")]
public OpenWeatherSys? Sys { get; set; }

[JsonPropertyName("rain")]
public Dictionary<string, double>? Rain { get; set; }  // hoặc object "1h"

[JsonPropertyName("snow")]
public Dictionary<string, double>? Snow { get; set; }
```

```csharp
public class OpenWeatherSys
{
    [JsonPropertyName("sunrise")]
    public long Sunrise { get; set; }

    [JsonPropertyName("sunset")]
    public long Sunset { get; set; }
}
```

Query OWM **giữ** `lat/lon` hoặc `city` — không đổi endpoint/validator.

---

## 3. Quy tắc map

### `dayPeriod` — Day / Night

**Ưu tiên 1 — `sys.sunrise` / `sys.sunset` + `dt` (cùng UTC unix):**

```
Day   nếu dt >= sunrise AND dt < sunset
Night nếu không
```

**Ưu tiên 2 (fallback)** khi thiếu `sys`: icon `weather[0].icon` kết thúc `d` → `Day`, `n` → `Night`.

**Ưu tiên 3:** mặc định `Day` + log warning.

### `skyCondition` — Rain / Sunny

**Rain** nếu **bất kỳ**:

- `weather[0].main` ∈ `Rain`, `Drizzle`, `Thunderstorm` (case-insensitive)
- JSON có object `rain` hoặc `snow` (có lượng mưa/tuyết)

**Sunny** nếu không thỏa Rain (gồm `Clear`, `Clouds`, `Mist`, `Fog`, …).

> **Quy ước:** Trời nhiều mây nhưng **không mưa** → `Sunny` (phù hợp game binary mưa/nắng).

---

## 4. Helper map

**File:** `Application/Helpers/WeatherConditionMapper.cs` (static)

```csharp
public static class WeatherConditionMapper
{
    public const string Day = "Day";
    public const string Night = "Night";
    public const string Rain = "Rain";
    public const string Sunny = "Sunny";

    public static string MapDayPeriod(OpenWeatherApiResponse payload);
    public static string MapSkyCondition(OpenWeatherApiResponse payload);
}
```

Unit test logic tách riêng nếu có test project sau này.

---

## 5. `WeatherService.MapToDto`

Chỉ gán 2 field:

```csharp
return new WeatherDto
{
    DayPeriod = WeatherConditionMapper.MapDayPeriod(payload),
    SkyCondition = WeatherConditionMapper.MapSkyCondition(payload)
};
```

Cache Redis serialize `WeatherDto` mới — **invalidate cache cũ** không cần migration (key format không đổi; payload JSON đổi → miss tự nhiên hoặc bump TTL).

---

## 6. Docs

- Cập nhật `docs/weather-api.md` — bảng response 2 field + quy tắc Rain/Sunny.

---

## Checklist

- [ ] `WeatherDto` 2 properties
- [ ] Parse `sys`, `rain`, `snow` từ OWM
- [ ] Mapper + fallback day/night
- [ ] `dotnet build`
- [ ] Swagger sample phản ánh JSON mới
