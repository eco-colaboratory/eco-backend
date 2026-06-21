# eco-backend — Architecture Guide

Tài liệu này mô tả kiến trúc, luồng xử lý HTTP và **checklist thêm API mới**. Dùng làm reference khi implement feature (ví dụ: `/ck:plan`, `/ck:cook`).

**Stack:** .NET 8, ASP.NET Core Web API, EF Core 8 + PostgreSQL, JWT Bearer, FluentValidation, AutoMapper, Swagger.

---

## 1. Tổng quan solution

```
eco-backend.sln
├── API/              ← Entry point (Controllers, Validators, Program.cs)
├── Application/      ← Business logic (Services, DTOs, Interfaces, Mapper)
├── Domain/           ← Entities, Enums, Repository interfaces (không phụ thuộc layer khác)
└── Infrastructure/   ← EF Core, Repositories, Migrations, Seeder
```

### Phụ thuộc giữa các project

```
API ──────────► Application
  └──────────► Infrastructure

Application ──► Domain

Infrastructure ──► Application ──► Domain
```

| Layer | Được phép reference | Không được |
|-------|---------------------|------------|
| **Domain** | (không có) | Application, Infrastructure, API |
| **Application** | Domain | Infrastructure, API |
| **Infrastructure** | Application, Domain | API |
| **API** | Application, Infrastructure | — (composition root) |

> **Lưu ý:** `Infrastructure` reference `Application` (không phải chỉ Domain). Repository implementation nằm Infrastructure nhưng interface nằm `Domain/Repositories`.

---

## 2. Cấu trúc thư mục theo layer

### Domain (`Domain/`)

| Thư mục | Vai trò |
|---------|---------|
| `Entities/` | Entity map DB (`User`, `Item`, `ApiConfig`, …) |
| `Abstraction/BaseEntity.cs` | Audit + soft delete: `IsDeleted`, `CreatedAt`, `UpdatedAt`, … |
| `Enums/` | `UserRole`, `ItemType`, … |
| `Repositories/` | Interface: `IGenericRepository<T>`, `IItemRepository`, `IUnitOfWork`, … |

Entity thường có `Guid Id` riêng (ngoài `BaseEntity`).

### Application (`Application/`)

| Thư mục | Vai trò |
|---------|---------|
| `DTOs/{Feature}/` | Request/response: `AddXRequest`, `UpdateXRequest`, `XDto`, `XQueryParameters` |
| `Interfaces/` | `IXxxService` — contract cho controller |
| `Services/` | `XxxService` — nghiệp vụ, gọi `IUnitOfWork` |
| `Mapper/MappingProfile.cs` | AutoMapper: Entity ↔ Dto, Request → Entity |
| `Helpers/` | `ApiResponse<T>`, `ApiError`, `PaginationMeta`, `JwtHelper`, … |

### Infrastructure (`Infrastructure/`)

| Thư mục | Vai trò |
|---------|---------|
| `Data/AppDbContext.cs` | `DbSet<T>`, fluent config quan hệ |
| `Data/Seeder.cs` | Seed data khi startup |
| `Repositories/` | `GenericRepository<T>`, `XxxRepository`, `UnitOfWork` |
| `Migrations/` | EF migrations PostgreSQL |

### API (`API/`)

| Thư mục | Vai trò |
|---------|---------|
| `Controllers/` | HTTP endpoints, auth attributes |
| `FluentValidation/` | `AddXValidator`, `UpdateXValidator` |
| `Middlewares/` | `GlobalExceptionHandler` (có sẵn, **chưa** gắn trong `Program.cs`) |
| `Program.cs` | DI, JWT, CORS, Swagger, migrate, pipeline |

---

## 3. Pipeline HTTP (thứ tự middleware)

```
Request
  → HTTPS Redirection
  → CORS (AllowFrontend)
  → Authentication (JWT)
  → Authorization ([Authorize])
  → Rate Limiter (sliding: 60/10s)
  → Controller action
  → (FluentValidation auto trước action nếu có body DTO)
Response
```

Startup (`Program.cs`):

- Load `.env` (`DotNetEnv`)
- `MigrateAsync` + `Seeder.SeedAsync`
- Map controllers với rate limiting

**Biến môi trường thường dùng:** `DB_CONNECTION_STRING`, `JWT_ISSUER`, `JWT_AUDIENCE`, `JWT_KEY`, `ALLOWED_ORIGIN`.

---

## 4. Luồng một API hoạt động (ví dụ `POST /api/apiconfigs`)

Ví dụ thực tế trong codebase: **Admin tạo ApiConfig**.

### 4.1 Sơ đồ tổng thể

```mermaid
sequenceDiagram
    participant Client
    participant Pipeline as ASP.NET Pipeline
    participant Ctrl as ApiConfigsController
    participant FV as AddApiConfigValidator
    participant Svc as ApiConfigService
    participant UoW as UnitOfWork
    participant Repo as ApiConfigRepository
    participant DB as PostgreSQL

    Client->>Pipeline: POST + Bearer JWT
    Pipeline->>Pipeline: AuthN / AuthZ (Admin|SuperAdmin)
    Pipeline->>Ctrl: AddApiConfig(AddApiConfigRequest)
    Ctrl->>FV: FluentValidation (auto)
    alt validation fail
        FV-->>Client: 400 ApiError
    end
    Ctrl->>Svc: AddApiConfigAsync(request)
    Svc->>UoW: BeginTransactionAsync()
    Svc->>Svc: Map → ApiConfig, Id = NewGuid
    Svc->>Repo: AddAsync(entity)
    Svc->>UoW: CommitAsync() / SaveChanges
    Repo->>DB: INSERT
    Svc-->>Ctrl: (ApiResponse, null)
    Ctrl-->>Client: 200 OK + ApiResponse ApiConfigDto
```

### 4.2 Từng bước theo class

| Bước | Class / file | Việc làm |
|------|----------------|----------|
| 1 | `ApiConfigsController` | `[Authorize(Roles = "Admin,SuperAdmin")]`, nhận `[FromBody] AddApiConfigRequest` |
| 2 | `AddApiConfigValidator` | `Name`, `BaseUrl` (URL http/https), `ApiKey` required; `RefreshInterval > 0` |
| 3 | `IApiConfigService` / `ApiConfigService` | Orchestrate nghiệp vụ |
| 4 | `IMapper` / `MappingProfile` | `AddApiConfigRequest` → `ApiConfig` |
| 5 | `IUnitOfWork` | `BeginTransactionAsync()` → `ApiConfigs.AddAsync` → `CommitAsync()` |
| 6 | `IApiConfigRepository` | Kế thừa `IGenericRepository<ApiConfig>` → `GenericRepository` → `DbSet` |
| 7 | `AppDbContext` | `DbSet<ApiConfig> ApiConfigs` |
| 8 | Controller | `Ok(ApiResponse<ApiConfigDto>)` hoặc `StatusCode` + `ApiError` |

### 4.3 Pattern controller (chuẩn dự án)

Service **không** throw để controller bắt — trả **tuple**:

```csharp
var (successResponse, errorResponse) = await _xxxService.SomeActionAsync(...);
if (errorResponse != null)
    return StatusCode(errorResponse.Code ?? 400, errorResponse);
return Ok(successResponse);
```

### 4.4 Pattern service (ghi / cập nhật có transaction)

```csharp
await _unitOfWork.BeginTransactionAsync();
var entity = _mapper.Map<Entity>(request);
entity.Id = Guid.NewGuid();
await _unitOfWork.{Repo}.AddAsync(entity);
var result = await _unitOfWork.CommitAsync();
if (result > 0)
    return (ApiResponse<Dto>.Create(_mapper.Map<Dto>(entity), "…"), null);
return (null, ApiError.Create(500, "Failed to …"));
```

### 4.5 Ví dụ đọc có phân trang (`GET /api/items`)

| Bước | Khác biệt so với POST |
|------|------------------------|
| Controller | `[AllowAnonymous]` trên GET (nếu public) |
| Service | Gọi `GetItemsAsync` trên repository custom (filter, sort, page) |
| Response | `ApiResponse<IEnumerable<ItemDto>>` + `PaginationMeta` trong `MetaData` |

---

## 5. Contract response / error

### Thành công — `ApiResponse<T>`

```json
{
  "isSuccess": true,
  "message": "ApiConfig added successfully",
  "data": { },
  "metaData": null
}
```

List có pagination: `metaData` = `PaginationMeta` (`currentPage`, `pageSize`, `totalItems`, `totalPages`).

### Lỗi — `ApiError`

```json
{
  "status": false,
  "code": 400,
  "message": "RefreshInterval must be greater than 0.",
  "data": null
}
```

- FluentValidation fail → `400` (cấu hình `InvalidModelStateResponseFactory` trong `Program.cs`)
- Service business error → `ApiError.Create(code, message)` + controller `StatusCode`
- Auth fail → `401` / `403` (framework)

---

## 6. Authentication & phân quyền

| Role (`Domain.Enums.UserRole`) | JWT claim | Dùng trong |
|--------------------------------|-----------|------------|
| `Player` | `Player` | User thường |
| `Admin` | `Admin` | CRUD admin |
| `SuperAdmin` | `SuperAdmin` | CRUD admin |

```csharp
[Authorize(Roles = "Admin,SuperAdmin")]  // cả controller
[AllowAnonymous]                        // override từng action (GET public)
```

`AuthController`: login / register / refresh — **không** `[Authorize]`.

---

## 7. Unit of Work & Repository

```
IUnitOfWork
├── Users              (IUserRepository)
├── FlowerTemplates
├── Synergies
├── Decors
├── Items
└── ApiConfigs         (IApiConfigRepository)
```

- **Generic CRUD:** `IGenericRepository<T>` — `GetByIdAsync`, `AddAsync`, `Update`, `Delete`, `GetAllAsync`
- **Query phức tạp:** mở rộng `IXxxRepository` (vd. `GetItemsAsync` với pagination)
- **UnitOfWork:** `BeginTransactionAsync()` + `CommitAsync()` (SaveChanges + commit transaction)

Đăng ký DI (`Program.cs`):

```csharp
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IXxxRepository, XxxRepository>();
builder.Services.AddScoped<IXxxService, XxxService>();
builder.Services.AddTransient<IValidator<AddXxxRequest>, AddXxxValidator>();
```

AutoMapper: `builder.Services.AddAutoMapper(..., typeof(MappingProfile).Assembly);`

---

## 8. Checklist: thêm API mới cho entity `{X}`

Thay `{X}` = tên feature (vd. `Product`). Route mặc định: `/api/{x}s` (controller name plural).

### A. Domain (nếu entity chưa có)

- [ ] `Domain/Entities/{X}.cs` (kế thừa `BaseEntity` nếu cần audit/soft delete)
- [ ] `Domain/Repositories/I{X}Repository.cs` : `IGenericRepository<{X}>`
- [ ] Thêm `I{X}Repository {X}s` vào `IUnitOfWork`

### B. Infrastructure

- [ ] `DbSet<{X}>` trong `AppDbContext` (+ `OnModelCreating` nếu có quan hệ)
- [ ] `Infrastructure/Repositories/{X}Repository.cs`
- [ ] Cập nhật `UnitOfWork` constructor + property
- [ ] Migration (nếu schema mới):  
  `dotnet ef migrations add <Name> --project Infrastructure --startup-project API`

### C. Application

- [ ] `Application/DTOs/{X}/Add{X}Request.cs` (và `Update`, `Dto`, `QueryParameters` nếu cần)
- [ ] `Application/Interfaces/I{X}Service.cs`
- [ ] `Application/Services/{X}Service.cs` — tuple `(ApiResponse, ApiError)`
- [ ] Map trong `Application/Mapper/MappingProfile.cs`

### D. API

- [ ] `API/FluentValidation/Add{X}Validator.cs` (+ Update nếu có)
- [ ] `API/Controllers/{X}sController.cs`
- [ ] Đăng ký DI trong `Program.cs` (repository, service, validator)

### E. Auth (chọn một)

- [ ] Admin only: `[Authorize(Roles = "Admin,SuperAdmin")]` trên controller
- [ ] Public read: `[AllowAnonymous]` trên GET
- [ ] Auth user: `[Authorize]` không role

### F. Verify

- [ ] `dotnet build`
- [ ] Test Swagger: validation, 401/403, success body `ApiResponse`

---

## 9. Bảng map nhanh — feature hiện có

| Entity | Controller | Service | Repository |
|--------|------------|---------|------------|
| User / Auth | `AuthController`, `UserController` | `UserService` | `UserRepository` |
| Item | `ItemsController` | `ItemService` | `ItemRepository` |
| Decor | `DecorsController` | `DecorService` | `DecorRepository` |
| FlowerTemplate | `FlowerTemplatesController` | `FlowerTemplateService` | `FlowerTemplateRepository` |
| Synergy | `SynergiesController` | `SynergyService` | `SynergyRepository` |
| ApiConfig | `ApiConfigsController` | `ApiConfigService` | `ApiConfigRepository` |
| CoinPackage / PaymentOrder | `PaymentsController` | `PaymentService` | `CoinPackageRepository`, `PaymentOrderRepository` |

---

## 10. Quy ước đặt tên

| Loại | Quy ước | Ví dụ |
|------|---------|-------|
| Controller | `{Entity}sController` | `ApiConfigsController` |
| Service | `{Entity}Service` | `ApiConfigService` |
| Interface service | `I{Entity}Service` | `IApiConfigService` |
| Request thêm | `Add{Entity}Request` | `AddApiConfigRequest` |
| Validator | `Add{Entity}Validator` | `AddApiConfigValidator` |
| DTO trả về | `{Entity}Dto` | `ApiConfigDto` |
| Route | `api/[controller]` | `/api/apiconfigs` |

---

## 11. Lệnh hữu ích

```bash
# Build
dotnet build eco-backend.sln

# Migration (từ thư mục solution)
dotnet ef migrations add <MigrationName> --project Infrastructure --startup-project API
dotnet ef database update --project Infrastructure --startup-project API

# Chạy API
dotnet run --project API
```

Swagger (Development): `https://localhost:<port>/swagger`

---

## 12. Ghi chú khi mở rộng

- **Soft delete:** set `IsDeleted = true` + `Update`, không `Delete` cứng (xem `ItemService.DeleteItemAsync`).
- **ApiKey / secret:** cân nhắc không trả plain text ở GET public; encrypt at rest nếu production.
- **GlobalExceptionHandler:** file có sẵn; muốn dùng thì thêm `app.UseMiddleware<GlobalExceptionHandler>()` đầu pipeline.
- **Plan feature mới:** `plans/{slug}/plan.md` + `/ck:cook plans/{slug}/plan.md`.

---

*Cập nhật lần cuối: theo codebase sau feature Coin Top-up via PayOS (CoinPackage, PaymentOrder, PaymentService, PaymentsController).*
