# Phase 01: Fix Default Sort CreatedAt DESC

**Phụ thuộc:** Không  
**Mục tiêu:** Synergy list API sort mặc định giống 4 API còn lại khi không truyền `sortBy`.

---

## 1. Sửa `SynergyRepository.GetSynergiesAsync`

**File:** `Infrastructure/Repositories/SynergyRepository.cs`

### Thay đổi bắt buộc

**A. Nhánh `sortBy` null/empty** — luôn DESC, giống Item/Decor:

```csharp
// Trước
else
{
    query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);
}

// Sau
else
{
    query = query.OrderByDescending(s => s.CreatedAt);
}
```

**B. Nhánh `sortBy` không phải `"name"`** (default trong if-else hiện tại) — luôn `CreatedAt DESC`:

```csharp
// Trước (else của if sortBy == "name")
query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);

// Sau
query = query.OrderByDescending(s => s.CreatedAt);
```

**C. (Khuyến nghị)** Refactor if-else thành `switch` giống `ItemRepository` cho đồng nhất:

```csharp
if (!string.IsNullOrWhiteSpace(sortBy))
{
    switch (sortBy.ToLower())
    {
        case "name":
            query = sortDescending ? query.OrderByDescending(s => s.Name) : query.OrderBy(s => s.Name);
            break;
        case "createdat":
            query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);
            break;
        default:
            query = query.OrderByDescending(s => s.CreatedAt);
            break;
    }
}
else
{
    query = query.OrderByDescending(s => s.CreatedAt);
}
```

> Thêm case `"createdat"` cho đồng bộ với `UserRepository` — client có thể sort CreatedAt ASC/DESC khi truyền explicit `sortBy`.

---

## 2. Tùy chọn — Shared helper (chỉ nếu user chọn refactor)

**File mới:** `Infrastructure/Repositories/QuerySortHelper.cs`

```csharp
internal static class QuerySortHelper
{
    public static IQueryable<T> OrderByCreatedAtDescending<T>(IQueryable<T> query)
        where T : BaseEntity
        => query.OrderByDescending(e => e.CreatedAt);
}
```

Gọi từ 5 repository thay 5 block `else { OrderByDescending CreatedAt }` — giảm drift tương lai.

**Không bắt buộc** nếu user chọn fix-minimal (chỉ Synergy).

---

## 3. Cập nhật comment QueryParameters (khuyến nghị)

Thêm vào 5 file `*QueryParameters.cs`:

```csharp
/// <summary>Sort field. Mặc định: createdAt DESC (mới nhất trước) khi bỏ qua.</summary>
public string? SortBy { get; set; }
```

---

## Checklist

- [ ] `SynergyRepository` — else null sortBy → `OrderByDescending(CreatedAt)`
- [ ] `SynergyRepository` — unknown sortBy → `OrderByDescending(CreatedAt)`
- [ ] (Optional) case `"createdat"` explicit sort
- [ ] (Optional) `QuerySortHelper` + refactor 5 repos
- [ ] (Optional) comment QueryParameters
- [ ] `dotnet build` pass
- [ ] Smoke: `GET /api/synergies` không params → newest first

## Tham chiếu chuẩn

```42:45:Infrastructure/Repositories/ItemRepository.cs
else
{
    query = query.OrderByDescending(i => i.CreatedAt);
}
```
