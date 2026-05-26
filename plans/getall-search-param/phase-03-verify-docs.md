# Phase 03: Verify & Docs

**Phụ thuộc:** Phase 01 + 02  
**Mục tiêu:** Build pass, smoke test Swagger, cập nhật tài liệu nếu cần.

---

## 1. Build

```bash
dotnet build eco-backend.sln
```

Kỳ vọng: `0 Error(s)`.

---

## 2. Swagger smoke test

| Endpoint | Test |
|----------|------|
| `GET /api/items?search=...` | Kết quả lọc theo name |
| `GET /api/decors?search=...` | Tương tự |
| `GET /api/synergies?search=...` | Tương tự |
| `GET /api/flowertemplates?search=...` | Tương tự |
| `GET /api/user?search=...` | JWT Admin; khớp email/username/tên |
| Mỗi endpoint không `search` | Hành vi như trước |

---

## 3. Docs (tùy chọn)

Có thể bổ sung 1 dòng vào `CLAUDE.md` mục GetAll:

> Query list hỗ trợ `search` (optional, ILike trên Name hoặc user fields).

Hoặc file `docs/api-query-parameters.md` — **không bắt buộc** nếu user không yêu cầu.

---

## Checklist

- [ ] `dotnet build` pass
- [ ] Swagger hiển thị param `search` trên 5 GET list
- [ ] `plan.md` Status → ✅ Implemented (sau cook)
