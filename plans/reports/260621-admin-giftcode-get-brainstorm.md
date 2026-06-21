# Brainstorm: Admin Gift Code List & Detail API

**Date:** 2026-06-21

## Ideas Explored

- **List đơn giản (không phân trang):** Trả toàn bộ, đơn giản nhất — bị loại vì không scale khi số gift code tăng.
- **List có phân trang (được chọn):** Dùng page/pageSize, nhất quán với pattern GameTipRepository đang dùng trong codebase.
- **List có filter/search:** Lọc theo IsActive, tìm theo code — bị loại vì admin chưa cần ở giai đoạn hiện tại.
- **Detail endpoint riêng:** Admin cần xem rewards của từng gift code khi edit — được giữ lại.

## User's Direction

Cần list có phân trang + detail endpoint. Không cần filter/search ở giai đoạn này.
Lý do chọn pagination: số gift code có thể tăng, cần cấu trúc đúng từ đầu thay vì refactor sau.

## Open Questions

- `GiftCodeRepository.cs` đã có `GetByIdAsync` chưa? — cần kiểm tra khi implement.
- `GiftCodeDto` hiện tại (từ create response) có đủ trường cho detail view không, hay cần bổ sung?

## Risks

1. **N+1 query:** Nếu quên `.Include(g => g.Rewards)`, mỗi gift code sẽ trigger thêm 1 query — cần eager load.
2. **DTO tái sử dụng:** `GiftCodeDto` hiện dùng cho create/update response — cần đảm bảo nó có đủ trường cho read response mà không phá vỡ contract hiện tại.
3. **pageSize không giới hạn:** Nếu không cap pageSize, admin có thể gọi pageSize=10000 — cần validate max 100.
