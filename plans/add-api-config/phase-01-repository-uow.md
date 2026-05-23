# Phase 01: Repository & UnitOfWork

**Phụ thuộc:** Entity `ApiConfig` + `DbSet<ApiConfig>` trong `AppDbContext` (đã có)  
**Mục tiêu:** Expose `ApiConfigs` qua UnitOfWork giống `Items`, `Decors`.

## 1. `IApiConfigRepository`

**Path:** `Domain/Repositories/IApiConfigRepository.cs`

```csharp
public interface IApiConfigRepository : IGenericRepository<ApiConfig>
{
}
```

Chưa cần method custom (chỉ Add). Khi thêm GET có pagination, mở rộng interface sau.

## 2. `ApiConfigRepository`

**Path:** `Infrastructure/Repositories/ApiConfigRepository.cs`

```csharp
public class ApiConfigRepository : GenericRepository<ApiConfig>, IApiConfigRepository
{
    public ApiConfigRepository(AppDbContext context) : base(context) { }
}
```

## 3. `IUnitOfWork`

**File:** `Domain/Repositories/IUnitOfWork.cs`

Thêm property:

```csharp
IApiConfigRepository ApiConfigs { get; }
```

## 4. `UnitOfWork`

**File:** `Infrastructure/Repositories/UnitOfWork.cs`

- Thêm field/property `public IApiConfigRepository ApiConfigs { get; }`
- Constructor: thêm parameter `IApiConfigRepository apiConfigs`, gán `ApiConfigs = apiConfigs`

## Checklist

- [ ] Interface + implementation compile
- [ ] UoW resolve được `ApiConfigs` trong service layer

## Tham chiếu pattern

- `IItemRepository` / `ItemRepository` — kế thừa `IGenericRepository<T>`
- `UnitOfWork` constructor injection cho từng repository
