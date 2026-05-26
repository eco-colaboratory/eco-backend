# Phase 02: Application — QueryParameters & Services

**Phụ thuộc:** Phase 01  
**Mục tiêu:** Expose `search` qua DTO và truyền xuống repository.

---

## 1. Thêm property `Search` vào 5 QueryParameters

Cùng pattern cho mọi file:

```csharp
/// <summary>Tìm kiếm (contains, không phân biệt hoa thường). Bỏ qua nếu null hoặc rỗng.</summary>
public string? Search { get; set; }
```

| File |
|------|
| `Application/DTOs/Item/ItemQueryParameters.cs` |
| `Application/DTOs/Decor/DecorQueryParameters.cs` |
| `Application/DTOs/Synergy/SynergyQueryParameters.cs` |
| `Application/DTOs/FlowerTemplate/FlowerTemplateQueryParameters.cs` |
| `Application/DTOs/User/UserQueryParameters.cs` |

ASP.NET Core bind tự động: `?search=keyword`.

---

## 2. Cập nhật 5 Service — truyền `queryParams.Search`

**Ví dụ `ItemService.GetAllItemsAsync`:**

```csharp
var (items, totalCount) = await _unitOfWork.Items.GetItemsAsync(
    queryParams.Type,
    queryParams.IsDeleted,
    queryParams.Search,      // NEW
    queryParams.SortBy,
    queryParams.SortDescending,
    queryParams.Page,
    queryParams.PageSize
);
```

| Service | Method |
|---------|--------|
| `ItemService` | `GetAllItemsAsync` |
| `DecorService` | `GetAllDecorsAsync` |
| `SynergyService` | `GetSynergiesAsync` |
| `FlowerTemplateService` | `GetAllFlowerTemplatesAsync` |
| `UserService` | `GetAllPlayersAsync` |

**Không** đổi message response / `ApiResponse` — chỉ filter dữ liệu.

---

## Checklist

- [ ] 5 QueryParameters có `Search`
- [ ] 5 service gọi repo với đúng thứ tự tham số (khớp interface phase 01)
- [ ] Controller không cần sửa
- [ ] Không thêm FluentValidation query (out of scope)
