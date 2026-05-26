# Plan: Thêm search param cho tất cả API GetAll

**Mode:** `--hard` — 5 feature × 3 layer (DTO → Repository → Service), pattern lặp nhưng đồng bộ  
**Phạm vi:** Thêm query param `search` (optional) cho 5 endpoint GET list có phân trang  
**Trạng thái:** ✅ Implemented

## Session Notes
<!-- Updated by cook automatically — do not edit manually -->

**Last active:** 2026-05-23
**Phase in progress:** —
**Status:** Plan created; chờ cook

### Decisions made this session
- Tên param: `search` (C# property `Search`)
- Tìm kiếm không phân biệt hoa thường (PostgreSQL `EF.Functions.ILike`)
- `search` null/rỗng/whitespace → không lọc (trả về như hiện tại)
- Catalog entities (Item, Decor, Synergy, FlowerTemplate): lọc theo `Name` contains
- User (admin list players): lọc theo `Email`, `Username`, `FirstName`, `LastName`

### Next immediate action
- `/ck:cook --hard plans/getall-search-param/plan.md`

---

## Scope Challenge

```
Exists?     → Chưa có search trên bất kỳ GetAll nào.
Minimum?    → string? Search trên 5 QueryParameters + filter ở 5 Repository.
Complexity? → Hard — 5 repo + 5 interface + 5 service pass-through; logic đơn giản.
Mode:       Hard
Test:       default
```

**Spec Quality Check:** Không có spec.md — requirements rõ (**PASS**).

---

## API bị ảnh hưởng

| # | Method | Route | QueryParameters | Trường search |
|---|--------|-------|-----------------|---------------|
| 1 | `GET` | `/api/items` | `ItemQueryParameters` | `Name` |
| 2 | `GET` | `/api/decors` | `DecorQueryParameters` | `Name` |
| 3 | `GET` | `/api/synergies` | `SynergyQueryParameters` | `Name` |
| 4 | `GET` | `/api/flowertemplates` | `FlowerTemplateQueryParameters` | `Name` |
| 5 | `GET` | `/api/user` | `UserQueryParameters` | `Email`, `Username`, `FirstName`, `LastName` |

**Không** trong phạm vi: `GET` by id, Auth profile, ApiConfig (chưa có list).

---

## Contract

### Query param mới (tất cả GetAll)

| Param | Type | Bắt buộc | Mô tả |
|-------|------|----------|--------|
| `search` | `string?` | Không | Chuỗi tìm kiếm; trim; rỗng = bỏ qua |

**Ví dụ:**

```
GET /api/items?search=hoe&page=1&pageSize=10
GET /api/user?search=nguyen&isBanned=false
```

### Hành vi

1. **Contains, không phân biệt hoa thường** — dùng `EF.Functions.ILike` (PostgreSQL).
2. **Pagination** — `totalCount` và `Skip/Take` áp dụng **sau** khi filter search (đếm đúng số bản ghi khớp).
3. **Kết hợp filter hiện có** — `isDeleted`, `type`, `isBanned` vẫn hoạt động cùng `search` (AND).
4. **Sort** — không đổi; sort mặc định `CreatedAt DESC` khi không có `sortBy` (đã có `QuerySortHelper`).

---

## Kiến trúc

```mermaid
flowchart LR
    Client -->|"?search=..."| Controller
    Controller --> QueryParameters
    QueryParameters --> Service
    Service --> Repository
    Repository --> SearchQueryHelper
    SearchQueryHelper -->|ILike| PostgreSQL
```

| Layer | Thay đổi |
|-------|----------|
| **Application** | `Search` trên 5 `*QueryParameters`; service truyền xuống repo |
| **Domain** | 5 `I*Repository` — thêm `string? search` vào signature list method |
| **Infrastructure** | `SearchQueryHelper` + filter trong 5 repository |

---

## Phases

| Phase | File | Nội dung |
|-------|------|----------|
| 1 | [phase-01-infrastructure-search.md](./phase-01-infrastructure-search.md) | `SearchQueryHelper`, cập nhật 5 repository + interface |
| 2 | [phase-02-application-dtos-services.md](./phase-02-application-dtos-services.md) | 5 QueryParameters + 5 service pass `Search` |
| 3 | [phase-03-verify-docs.md](./phase-03-verify-docs.md) | Build, Swagger smoke test, ghi chú docs |

---

## Files tạo / sửa (tổng hợp)

**Tạo mới**

- `Infrastructure/Repositories/SearchQueryHelper.cs`

**Sửa**

- `Application/DTOs/Item/ItemQueryParameters.cs`
- `Application/DTOs/Decor/DecorQueryParameters.cs`
- `Application/DTOs/Synergy/SynergyQueryParameters.cs`
- `Application/DTOs/FlowerTemplate/FlowerTemplateQueryParameters.cs`
- `Application/DTOs/User/UserQueryParameters.cs`
- `Domain/Repositories/IItemRepository.cs` (+ 4 interface tương ự)
- `Infrastructure/Repositories/ItemRepository.cs` (+ 4 repo)
- `Application/Services/ItemService.cs` (+ 4 service)

**Controller:** không sửa — đã bind `[FromQuery] *QueryParameters`.

---

## Test plan

1. `GET /api/items?search=water` → chỉ item có `name` chứa "water" (không phân biệt hoa thường).
2. `GET /api/items?search=` hoặc không có `search` → giống trước khi thêm feature.
3. `GET /api/user?search=player1` → khớp username/email/tên.
4. `GET /api/decors?search=xyz` không khớp → `data: []`, `metaData.totalItems: 0`.
5. Kết hợp `search` + `isDeleted=false` + `sortBy=name` → filter + sort đúng.
6. `dotnet build` pass.

---

## Risks

| Mức | Rủi ro | Mitigation |
|-----|--------|------------|
| LOW | `%` hoặc `_` trong `search` là wildcard SQL LIKE | Escape `%` và `_` trong helper trước khi ILike |
| LOW | Search quá ngắn (1 ký tự) trả nhiều kết quả | Chấp nhận v1; có thể thêm min length sau |
| LOW | User search nhiều cột — index | Chấp nhận v1; cân nhắc index GIN/trigram sau nếu chậm |

---

## Out of scope

- Full-text search / Elasticsearch
- Search trên GET by id
- FluentValidation riêng cho query string (có thể thêm `MaxLength(200)` sau)
- Search trên ApiConfig list (chưa có API)
