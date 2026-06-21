# Admin API — Game Tips (Mẹo Chơi)

> **Tài liệu đầy đủ cho frontend:** xem [`docs/api-game-tips.md`](../api-game-tips.md) — mô tả chi tiết từng endpoint, model, validation và gợi ý thiết kế UI admin.

Quản lý nội dung **Mẹo Chơi** qua Swagger (v1 — không có web dashboard).

## Đăng nhập

1. Chạy API: `dotnet run --project API`
2. Mở Swagger → `POST /api/auth/login`
3. Body: `{ "username": "ecoadmin", "password": "ecoadmin" }`
4. Copy `accessToken` → nút **Authorize** → `Bearer {token}`

## Endpoints

| Method | Route | Auth | Mô tả |
|--------|-------|------|-------|
| GET | `/api/gametips` | Public | Danh sách tip active (game client dùng) |
| GET | `/api/gametips/{id}` | Public | Chi tiết một tip |
| POST | `/api/gametips` | Admin | Tạo tip mới |
| PUT | `/api/gametips/{id}` | Admin | Sửa tip |
| DELETE | `/api/gametips/{id}` | Admin | Soft delete |

> Route thực tế: `GameTipsController` → `/api/gametips` (ASP.NET pluralization).

## Tạo tip mới

```json
POST /api/gametips
{
  "title": "Thu Hoạch",
  "content": "Thu hoạch khi cây đạt giai đoạn cuối để nhận hoa và XP...",
  "sortOrder": 1,
  "isActive": true
}
```

- `title`: nhãn tab + tiêu đề trong panel (max 100 ký tự)
- `content`: một đoạn văn plain text (max 3000 ký tự)
- `sortOrder`: thứ tự tab (0 = trái nhất)

## Query GET (admin xem cả inactive)

```
GET /api/gametips?isActive=false&isDeleted=false
```

Mặc định public GET: `isActive=true`, `isDeleted=false`.

## Response envelope

```json
{
  "isSuccess": true,
  "message": "Game tips retrieved successfully",
  "data": [
    {
      "id": "b0000000-0001-4001-8001-000000000001",
      "title": "Hệ Sinh Thái",
      "content": "...",
      "sortOrder": 0,
      "isActive": true,
      "isDeleted": false
    }
  ],
  "metaData": { "currentPage": 1, "pageSize": 50, "totalItems": 1, "totalPages": 1 }
}
```
