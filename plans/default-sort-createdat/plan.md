# Plan: Default Sort CreatedAt DESC cho GetAll APIs

**Mode:** `--fast` — audit + sửa 1 repository lệch chuẩn  
**Phạm vi:** 5 endpoint GET list có phân trang; khi client **không truyền** `sortBy` → sort `CreatedAt` giảm dần (mới nhất trước)  
**Trạng thái:** 🟡 Planned

## Session Notes
<!-- Updated by cook automatically — do not edit manually -->

**Last active:** 2026-05-23
**Phase in progress:** —
**Status:** Audit complete; 1 repo cần sửa

### Decisions made this session
- (chờ user xác nhận câu hỏi validation)

### Next immediate action
- Cook phase 01 sau khi user trả lời câu hỏi (nếu có)

---

## Scope Challenge

```
Exists?     → Hành vi đã có ở 4/5 repository; SynergyRepository lệch.
Minimum?    → Sửa SynergyRepository else-branch khi sortBy null/empty.
Complexity? → Fast — pattern quen, ≤ 2 file thay đổi (hoặc thêm helper nếu chọn refactor).
Mode:       Fast
Test:       default
```

---

## Kết quả audit GetAll APIs

| # | Endpoint | Controller | Repository | Khi `sortBy` null/empty | Verdict |
|---|----------|------------|------------|-------------------------|---------|
| 1 | `GET /api/items` | `ItemsController` | `ItemRepository.GetItemsAsync` | `OrderByDescending(CreatedAt)` | ✅ OK |
| 2 | `GET /api/decors` | `DecorsController` | `DecorRepository.GetDecorsAsync` | `OrderByDescending(CreatedAt)` | ✅ OK |
| 3 | `GET /api/flowertemplates` | `FlowerTemplatesController` | `FlowerTemplateRepository.GetFlowerTemplatesAsync` | `OrderByDescending(CreatedAt)` | ✅ OK |
| 4 | `GET /api/user` | `UserController.GetAllPlayers` | `UserRepository.GetPlayersAsync` | `OrderByDescending(CreatedAt)` | ✅ OK |
| 5 | `GET /api/synergies` | `SynergiesController` | `SynergyRepository.GetSynergiesAsync` | `OrderBy(CreatedAt)` vì `SortDescending=false` mặc định | ❌ SAI |

### Chi tiết lỗi Synergy

```44:47:Infrastructure/Repositories/SynergyRepository.cs
else
{
    query = sortDescending ? query.OrderByDescending(s => s.CreatedAt) : query.OrderBy(s => s.CreatedAt);
}
```

Client không truyền `sortBy` → rơi vào `else` → `SortDescending` default `false` → **cũ nhất trước**, ngược yêu cầu.

4 repo còn lại **bỏ qua** `sortDescending` khi `sortBy` rỗng và luôn dùng `OrderByDescending(CreatedAt)`:

```42:45:Infrastructure/Repositories/ItemRepository.cs
else
{
    query = query.OrderByDescending(i => i.CreatedAt);
}
```

---

## Quy tắc nghiệp vụ (sau khi fix)

1. **`sortBy` null / empty / whitespace** → luôn `CreatedAt DESC` (mới → cũ), **không** phụ thuộc `sortDescending`.
2. **`sortBy` có giá trị hợp lệ** (`name`, `price`, `level`, …) → áp dụng field đó; `sortDescending` quyết định ASC/DESC (giữ nguyên hành vi hiện tại).
3. **`sortBy` không hợp lệ** (unknown value) → fallback `CreatedAt DESC` (theo pattern `ItemRepository` `default` case).

---

## Phases

| Phase | File | Nội dung |
|-------|------|----------|
| 1 | [phase-01-fix-synergy-sort.md](./phase-01-fix-synergy-sort.md) | Sửa `SynergyRepository`; tùy chọn helper dùng chung + cập nhật comment QueryParameters |

---

## Files sửa

**Bắt buộc**
- `Infrastructure/Repositories/SynergyRepository.cs` — align else-branch + default case với Item/Decor

**Tùy chọn (nếu chọn refactor)**
- `Infrastructure/Repositories/QuerySortHelper.cs` (mới) — helper `ApplyCreatedAtDefaultSort`
- 5 repository files — gọi helper thay duplicate else-block

**Docs nhẹ (khuyến nghị)**
- 5 file `*QueryParameters.cs` — comment: `sortBy` mặc định = `createdAt` DESC khi bỏ qua

---

## Test plan

1. `GET /api/synergies` không query params → item đầu có `createdAt` mới hơn item sau (so với trước fix).
2. `GET /api/items`, `/decors`, `/flowertemplates`, `/user` không `sortBy` → vẫn DESC (regression pass).
3. `GET /api/synergies?sortBy=name` → sort theo name ASC (vì `sortDescending=false` default).
4. `GET /api/synergies?sortBy=name&sortDescending=true` → name DESC.
5. `dotnet build` pass.

---

## Out of scope

- Thêm GET list cho `ApiConfig`
- Đổi default `SortDescending` trên QueryParameters DTO
- Integration test project (nếu chưa có)

---

## Risks

| Mức | Rủi ro | Mitigation |
|-----|--------|------------|
| LOW | Client Synergy đang rely sort ASC khi không truyền param | Đúng spec user; breaking change có chủ đích cho Synergy |
| LOW | Drift giữa 5 repo nếu không refactor | Optional helper phase 1 |
