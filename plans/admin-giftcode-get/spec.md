# Spec: Admin Gift Code List & Detail API

**Date:** 2026-06-21
**Status:** Ready

---

## Problem Statement

Admin hiện không có cách nào xem danh sách gift code đã tạo. Cần thêm 2 GET endpoint để admin có thể xem toàn bộ danh sách (có phân trang) và xem chi tiết từng gift code kèm rewards.

---

## User Stories

- **[P1]** As an admin, I want to list all gift codes with pagination so that I can browse and manage them without loading everything at once.
  Accepted when: `GET /api/admin/gift-codes?page=1&pageSize=20` trả về danh sách gift code kèm `PaginationMeta` (currentPage, pageSize, totalItems, totalPages).

- **[P1]** As an admin, I want to view detail of a single gift code including all its rewards so that I can verify configuration before toggling or updating.
  Accepted when: `GET /api/admin/gift-codes/{id}` trả về GiftCodeDto đầy đủ kèm list rewards; trả 404 nếu không tồn tại.

---

## Functional Requirements

1. **FR-01** — `GET /api/admin/gift-codes` nhận query params `page` (default 1) và `pageSize` (default 20, max 100). Yêu cầu role Admin hoặc SuperAdmin.
2. **FR-02** — Response của list gồm: `items` (array GiftCodeDto), `pagination` (PaginationMeta). Mỗi item bao gồm: Id, Code, IsActive, ExpiryDate, UsageLimit, TimesUsed, và danh sách Rewards.
3. **FR-03** — `GET /api/admin/gift-codes/{id}` trả về GiftCodeDto đầy đủ. Trả `404 Not Found` nếu không tồn tại.
4. **FR-04** — Query phải eager-load Rewards (`.Include(g => g.Rewards)`) để tránh N+1.
5. **FR-05** — Repository dùng pattern tuple `(IEnumerable<GiftCode>, int TotalCount)` nhất quán với codebase hiện tại (xem GameTipRepository).

---

## Non-Functional Requirements

- **Performance:** List query với 1000 gift codes phải trả về trong < 300ms (có index trên Code column).
- **Security:** Cả 2 endpoint phải có `[Authorize(Roles = "Admin,SuperAdmin")]`.
- **Pagination:** pageSize tối đa 100 để tránh over-fetch.

---

## Success Criteria

- [ ] `GET /api/admin/gift-codes?page=1&pageSize=20` trả 200 với đúng cấu trúc `{ items, pagination }`.
- [ ] `GET /api/admin/gift-codes/{valid-id}` trả 200 với đủ trường kèm rewards.
- [ ] `GET /api/admin/gift-codes/{invalid-id}` trả 404.
- [ ] Unauthenticated request trả 401; Player role trả 403.
- [ ] Rewards được load sẵn (không trigger lazy loading thêm).

---

## Out of Scope

- Filter theo IsActive hoặc search theo code (không cần ở giai đoạn này).
- Sort (order by) tùy chỉnh.
- Player endpoint để xem gift code.

---

## Assumptions

- `GiftCodeDto` hiện có từ create/update response đã có đủ các trường — tái dùng, không tạo DTO mới.
- `PaginationMeta` class đã tồn tại trong codebase — tái dùng.
- `GetByIdAsync(Guid id)` chưa có trong `IGiftCodeRepository` — cần thêm.
- Database đã có index hợp lý trên bảng GiftCodes (primary key).

---

## Files Cần Thay Đổi

| File | Loại thay đổi |
|------|---------------|
| `Domain/Repositories/IGiftCodeRepository.cs` | Thêm `GetAllPagedAsync` + `GetByIdAsync` |
| `Infrastructure/Repositories/GiftCodeRepository.cs` | Implement 2 method mới |
| `Application/Interfaces/IGiftCodeService.cs` | Thêm `GetAllAsync` + `GetByIdAsync` |
| `Application/Services/GiftCodeService.cs` | Implement 2 method mới |
| `Application/DTOs/GiftCode/GiftCodeDto.cs` | Thêm `GiftCodeListResponse` DTO |
| `API/Controllers/AdminGiftCodesController.cs` | Thêm 2 GET action |
