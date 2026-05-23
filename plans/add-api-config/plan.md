# Plan: Add ApiConfig API (Admin)

**Mode:** `--fast` — một endpoint POST, bám pattern `AddItem` / `AddDecor`  
**Phạm vi:** Chỉ **tạo mới** ApiConfig; chưa GET/PUT/DELETE  
**Trạng thái:** Implemented (cook complete)

## Session Notes
<!-- Updated by cook automatically — do not edit manually -->

**Last active:** 2026-05-21
**Phase in progress:** complete
**Status:** All 3 phases implemented; build verified

### Decisions made this session
- Standard cook mode (user did not pass `--fast`)
- `BaseUrl` validated as absolute http/https URL via FluentValidation
- No migration — `ApiConfigs` table already exists

### Next immediate action
- Manual Swagger test with Admin JWT; optional GET/UPDATE in future phase

## Mục tiêu

Cung cấp `POST /api/apiconfigs` cho **Admin** và **SuperAdmin**, nhận `name`, `baseUrl`, `apiKey`, `refreshInterval` (phút, **> 0**), lưu vào bảng `ApiConfigs` (đã có migration + entity).

## Kiến trúc hiện tại (áp dụng)

```mermaid
flowchart LR
    Client --> ApiConfigsController
    ApiConfigsController --> IApiConfigService
    IApiConfigService --> IUnitOfWork
    IUnitOfWork --> IApiConfigRepository
    IApiConfigRepository --> AppDbContext
    ApiConfigsController --> AddApiConfigValidator
```

| Layer | Trách nhiệm |
|-------|----------------|
| **API** | Controller, `[Authorize(Roles = "Admin,SuperAdmin")]`, FluentValidation |
| **Application** | DTO, `IApiConfigService`, `ApiConfigService`, AutoMapper |
| **Domain** | `ApiConfig` entity (đã có), `IApiConfigRepository` |
| **Infrastructure** | `ApiConfigRepository`, đăng ký UoW + DI |

## API contract

| Thuộc tính | Giá trị |
|------------|---------|
| Method / path | `POST /api/apiconfigs` |
| Auth | Bearer JWT, role `Admin` hoặc `SuperAdmin` |
| Body | `AddApiConfigRequest` |
| Success | `200` + `ApiResponse<ApiConfigDto>` |
| Validation fail | `400` + `ApiError` (FluentValidation → `InvalidModelStateResponseFactory`) |
| Unauthenticated / forbidden | `401` / `403` (ASP.NET Core auth) |
| DB fail | `500` + `ApiError` |

### Request body

```json
{
  "name": "OpenWeather",
  "baseUrl": "https://api.openweathermap.org",
  "apiKey": "secret-key",
  "refreshInterval": 15
}
```

### Response data (`ApiConfigDto`)

Trả về sau khi tạo: `id`, `name`, `baseUrl`, `apiKey`, `refreshInterval`, `lastSyncedAt` (null lúc tạo), `isDeleted` (false). Cùng style `ItemDto` — admin endpoint nên trả đủ field; **ghi chú bảo mật:** các API GET sau này nên cân nhắc mask `apiKey`.

## Quy tắc nghiệp vụ

1. `RefreshInterval` phải **> 0** (phút) — FluentValidation `GreaterThan(0)`.
2. `Name`, `BaseUrl`, `ApiKey` bắt buộc, không rỗng.
3. `BaseUrl` nên validate dạng URL hợp lệ (`Must(BeAValidUrl)` hoặc `Uri.TryCreate`).
4. `LastSyncedAt` không nhận từ client — để `null` khi insert.
5. `Id` sinh `Guid.NewGuid()` trong service (giống `ItemService.AddItemAsync`).
6. Không cần migration mới — bảng `ApiConfigs` đã tồn tại.

## Phases

| Phase | File | Nội dung |
|-------|------|----------|
| 1 | [phase-01-repository-uow.md](./phase-01-repository-uow.md) | Repository + UnitOfWork | ✅ |
| 2 | [phase-02-application.md](./phase-02-application.md) | DTO, service, mapper | ✅ |
| 3 | [phase-03-api-di.md](./phase-03-api-di.md) | Controller, validator, `Program.cs` | ✅ |

## Files tạo / sửa (tổng hợp)

**Tạo mới**

- `Domain/Repositories/IApiConfigRepository.cs`
- `Infrastructure/Repositories/ApiConfigRepository.cs`
- `Application/DTOs/ApiConfig/AddApiConfigRequest.cs`
- `Application/DTOs/ApiConfig/ApiConfigDto.cs`
- `Application/Interfaces/IApiConfigService.cs`
- `Application/Services/ApiConfigService.cs`
- `API/Controllers/ApiConfigsController.cs`
- `API/FluentValidation/AddApiConfigValidator.cs`

**Sửa**

- `Domain/Repositories/IUnitOfWork.cs` — thêm `IApiConfigRepository ApiConfigs`
- `Infrastructure/Repositories/UnitOfWork.cs` — inject + property
- `Application/Mapper/MappingProfile.cs` — map `AddApiConfigRequest` ↔ `ApiConfig`, `ApiConfig` ↔ `ApiConfigDto`
- `API/Program.cs` — DI repository, service, validator

## Test plan (sau cook)

1. Login user Admin → lấy JWT.
2. `POST /api/apiconfigs` với body hợp lệ → `200`, `data.refreshInterval` đúng.
3. `refreshInterval: 0` hoặc âm → `400`, message validation.
4. Thiếu `name` / `baseUrl` / `apiKey` → `400`.
5. Gọi không token hoặc user role `User` → `401` / `403`.
6. `dotnet build` solution pass.

## Out of scope (phase sau)

- GET list / by id, UPDATE, soft-delete
- Unique constraint theo `Name`
- Mã hóa `ApiKey` at rest
- Background job sync theo `RefreshInterval`
