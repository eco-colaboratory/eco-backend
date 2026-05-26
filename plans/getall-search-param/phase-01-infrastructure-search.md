# Phase 01: Infrastructure — SearchQueryHelper & Repositories

**Phụ thuộc:** Không  
**Mục tiêu:** Helper tìm kiếm + filter `search` trong 5 repository list methods.

---

## 1. `SearchQueryHelper`

**Path:** `Infrastructure/Repositories/SearchQueryHelper.cs`

```csharp
internal static class SearchQueryHelper
{
    public static string? Normalize(string? search)
    {
        if (string.IsNullOrWhiteSpace(search)) return null;
        return EscapeLikeWildcards(search.Trim());
    }

    private static string EscapeLikeWildcards(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public static IQueryable<T> WhereNameContains<T>(
        IQueryable<T> query, string? search, Expression<Func<T, string>> nameSelector)
        where T : class
    {
        var term = Normalize(search);
        if (term == null) return query;

        var pattern = $"%{term}%";
        return query.Where(e => EF.Functions.ILike(nameSelector.Compile()(e), pattern));
        // Dùng expression tree thay vì Compile() — xem implementation thực tế khi cook
    }
}
```

**Lưu ý implementation:** Dùng expression tree / method generic với `EF.Property` hoặc overload cụ thể per entity để EF Core dịch được sang SQL (tránh `.Compile()`).

**Gợi ý pattern an toàn cho EF:**

```csharp
public static IQueryable<Item> FilterByName(IQueryable<Item> query, string? search)
{
    var term = Normalize(search);
    if (term == null) return query;
    return query.Where(i => EF.Functions.ILike(i.Name, $"%{term}%"));
}
```

Hoặc một helper generic:

```csharp
public static IQueryable<T> FilterByName<T>(IQueryable<T> query, string? search)
    where T : class
{
    var term = Normalize(search);
    if (term == null) return query;
    return query.Where(e => EF.Functions.ILike(EF.Property<string>(e, "Name"), $"%{term}%"));
}
```

**User — method riêng:**

```csharp
public static IQueryable<User> FilterPlayersBySearch(IQueryable<User> query, string? search)
{
    var term = Normalize(search);
    if (term == null) return query;
    var pattern = $"%{term}%";
    return query.Where(u =>
        EF.Functions.ILike(u.Email, pattern) ||
        EF.Functions.ILike(u.Username, pattern) ||
        EF.Functions.ILike(u.FirstName, pattern) ||
        EF.Functions.ILike(u.LastName, pattern));
}
```

---

## 2. Cập nhật interface Domain

Thêm parameter `string? search` **sau** các filter hiện có, **trước** `sortBy`:

| Interface | Method |
|-----------|--------|
| `IItemRepository` | `GetItemsAsync(..., string? search, string? sortBy, ...)` |
| `IDecorRepository` | `GetDecorsAsync(..., string? search, ...)` |
| `ISynergyRepository` | `GetSynergiesAsync(..., string? search, ...)` |
| `IFlowerTemplateRepository` | `GetFlowerTemplatesAsync(..., string? search, ...)` |
| `IUserRepository` | `GetPlayersAsync(..., string? search, ...)` |

---

## 3. Cập nhật 5 Repository

Trong mỗi method list, **sau** filter `isDeleted` / `type` / `isBanned`, **trước** `ApplySort`:

| Repository | Filter |
|------------|--------|
| `ItemRepository` | `SearchQueryHelper.FilterByName(query, search)` hoặc inline ILike `Name` |
| `DecorRepository` | tương tự `Name` |
| `SynergyRepository` | tương tự `Name` |
| `FlowerTemplateRepository` | tương tự `Name` |
| `UserRepository` | `SearchQueryHelper.FilterPlayersBySearch(query, search)` |

---

## Checklist

- [ ] `SearchQueryHelper` — normalize + escape wildcard
- [ ] 5 interface Domain cập nhật signature
- [ ] 5 repository implement filter + `totalCount` đúng sau filter
- [ ] `using Microsoft.EntityFrameworkCore` cho `EF.Functions`
- [ ] Không breaking change controller/service (phase 02 sẽ pass param)
