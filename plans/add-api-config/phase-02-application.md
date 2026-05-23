# Phase 02: Application Layer

**Phụ thuộc:** Phase 01  
**Mục tiêu:** DTO, service Add, AutoMapper.

## 1. DTOs

**Folder:** `Application/DTOs/ApiConfig/`

### `AddApiConfigRequest.cs`

| Property | Type | Ghi chú |
|----------|------|---------|
| `Name` | `string` | Required |
| `BaseUrl` | `string` | Required |
| `ApiKey` | `string` | Required |
| `RefreshInterval` | `int` | Minutes, validated > 0 ở API layer |

Không map `LastSyncedAt`, audit fields từ request.

### `ApiConfigDto.cs`

| Property | Type |
|----------|------|
| `Id` | `Guid` |
| `Name` | `string` |
| `BaseUrl` | `string` |
| `ApiKey` | `string` |
| `RefreshInterval` | `int` |
| `LastSyncedAt` | `DateTime?` |
| `IsDeleted` | `bool` |

## 2. `IApiConfigService`

**Path:** `Application/Interfaces/IApiConfigService.cs`

```csharp
Task<(ApiResponse<ApiConfigDto>? Success, ApiError? Error)> AddApiConfigAsync(AddApiConfigRequest request);
```

Return tuple `(Success, Error)` — **giống** `IItemService.AddItemAsync`.

## 3. `ApiConfigService`

**Path:** `Application/Services/ApiConfigService.cs`

Luồng (mirror `ItemService.AddItemAsync`):

```mermaid
sequenceDiagram
    participant S as ApiConfigService
    participant U as UnitOfWork
    participant R as ApiConfigs repo

    S->>U: BeginTransactionAsync()
    S->>S: Map request → ApiConfig, Id = Guid.NewGuid()
    S->>R: AddAsync(entity)
    S->>U: CommitAsync()
    alt result > 0
        S-->>Client: ApiResponse Create(dto, message)
    else
        S-->>Client: ApiError 500
    end
```

**Chi tiết implementation:**

1. Inject `IUnitOfWork`, `IMapper`.
2. `await _unitOfWork.BeginTransactionAsync()`.
3. `var config = _mapper.Map<ApiConfig>(request);`
4. `config.Id = Guid.NewGuid();` (entity đã có default nhưng service set rõ như Item).
5. `await _unitOfWork.ApiConfigs.AddAsync(config)`.
6. `var result = await _unitOfWork.CommitAsync()`.
7. Success: `ApiResponse<ApiConfigDto>.Create(_mapper.Map<ApiConfigDto>(config), "ApiConfig added successfully")`.
8. Fail: `ApiError.Create(500, "Failed to add ApiConfig")`.

**Không** set `LastSyncedAt` — EF/entity default `null`.

## 4. AutoMapper

**File:** `Application/Mapper/MappingProfile.cs`

```csharp
CreateMap<ApiConfig, ApiConfigDto>();
CreateMap<AddApiConfigRequest, ApiConfig>();
```

Không cần `ReverseMap` cho Add request.

## Checklist

- [ ] DTOs trong namespace `Application.DTOs.ApiConfig`
- [ ] Service chỉ một method `AddApiConfigAsync`
- [ ] Mapping profile đăng ký đủ 2 map

## Tham chiếu

```21:38:Application/Services/ItemService.cs
public async Task<(ApiResponse<ItemDto>? Success, ApiError? Error)> AddItemAsync(AddItemRequest request)
{
    await _unitOfWork.BeginTransactionAsync();
    var item = _mapper.Map<Item>(request);
    item.Id = Guid.NewGuid();
    await _unitOfWork.Items.AddAsync(item);
    var result = await _unitOfWork.CommitAsync();
    // ...
}
```
