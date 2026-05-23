# Phase 03: API, Validation & DI

**Phụ thuộc:** Phase 01, 02  
**Mục tiêu:** Endpoint POST, admin auth, FluentValidation, đăng ký DI.

## 1. `AddApiConfigValidator`

**Path:** `API/FluentValidation/AddApiConfigValidator.cs`

```csharp
public class AddApiConfigValidator : AbstractValidator<AddApiConfigRequest>
{
    public AddApiConfigValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.");

        RuleFor(x => x.BaseUrl)
            .NotEmpty().WithMessage("BaseUrl is required.")
            .Must(BeValidUrl).WithMessage("BaseUrl must be a valid URL.");

        RuleFor(x => x.ApiKey)
            .NotEmpty().WithMessage("ApiKey is required.");

        RuleFor(x => x.RefreshInterval)
            .GreaterThan(0).WithMessage("RefreshInterval must be greater than 0.");
    }

    private static bool BeValidUrl(string url) =>
        Uri.TryCreate(url, UriKind.Absolute, out var result)
        && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
}
```

## 2. `ApiConfigsController`

**Path:** `API/Controllers/ApiConfigsController.cs`

| Attribute | Giá trị |
|-----------|---------|
| `[Authorize(Roles = "Admin,SuperAdmin")]` | Cấp controller — **chỉ admin** cho mọi action |
| `[Route("api/[controller]")]` | → `/api/apiconfigs` |
| `[ApiController]` | |

**Action duy nhất (phase này):**

```csharp
[HttpPost]
[ProducesResponseType(typeof(ApiResponse<ApiConfigDto>), 200)]
[ProducesResponseType(typeof(ApiError), 400)]
[ProducesResponseType(typeof(ApiError), 500)]
public async Task<IActionResult> AddApiConfig([FromBody] AddApiConfigRequest request)
{
    var (successResponse, errorResponse) = await _apiConfigService.AddApiConfigAsync(request);
    if (errorResponse != null)
        return StatusCode(errorResponse.Code ?? 400, errorResponse);
    return Ok(successResponse);
}
```

Pattern xử lý lỗi giống `ItemsController.AddItem` — không `[AllowAnonymous]` trên POST.

## 3. `Program.cs` — DI

Thêm cùng block DI hiện có:

```csharp
// Repositories
builder.Services.AddScoped<IApiConfigRepository, ApiConfigRepository>();

// Services
builder.Services.AddScoped<IApiConfigService, ApiConfigService>();

// FluentValidation
builder.Services.AddTransient<IValidator<AddApiConfigRequest>, AddApiConfigValidator>();
```

Thêm `using`:

- `Application.DTOs.ApiConfig`
- (repository/service namespaces đã có pattern sẵn)

**Lưu ý:** `UnitOfWork` constructor phải nhận `IApiConfigRepository` — DI container resolve tự động khi đã register scoped.

## 4. Swagger

Không cần config thêm — security scheme Bearer global đã có; controller có `[Authorize]` → Swagger UI sẽ yêu cầu token khi test POST.

## Luồng end-to-end

```mermaid
sequenceDiagram
    participant Admin
    participant API
    participant FV as FluentValidation
    participant Svc as ApiConfigService
    participant DB as PostgreSQL

    Admin->>API: POST /api/apiconfigs + Bearer Admin
    API->>FV: Validate AddApiConfigRequest
    alt invalid
        FV-->>Admin: 400 ApiError
    end
    API->>Svc: AddApiConfigAsync
    Svc->>DB: INSERT ApiConfigs
    Svc-->>API: ApiResponse ApiConfigDto
    API-->>Admin: 200 OK
```

## Checklist

- [ ] Controller có `[Authorize(Roles = "Admin,SuperAdmin")]`
- [ ] Validator `RefreshInterval > 0`
- [ ] DI đủ 3 registration (repo, service, validator)
- [ ] `dotnet build` không lỗi
- [ ] Test manual qua Swagger với Admin JWT

## Tham chiếu auth

```11:14:API/Controllers/ItemsController.cs
[Authorize(Roles = "Admin,SuperAdmin")]
[Route("api/[controller]")]
[ApiController]
public class ItemsController : ControllerBase
```

POST Add **không** có `[AllowAnonymous]` — chỉ Admin/SuperAdmin gọi được.
