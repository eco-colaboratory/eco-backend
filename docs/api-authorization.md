# Phân quyền API — Admin & SuperAdmin

Tài liệu thống kê các endpoint yêu cầu role **Admin** hoặc **SuperAdmin** (`[Authorize(Roles = "Admin,SuperAdmin")]`).

_Cập nhật theo codebase hiện tại._

---

## Chi tiết theo controller

### `ApiConfigsController` — toàn bộ controller

Controller gắn `[Authorize(Roles = "Admin,SuperAdmin")]` ở cấp class → mọi action đều yêu cầu Admin/SuperAdmin.

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/apiconfigs` | Tạo cấu hình API |

---

### `UserController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `GET` | `/api/user` | Danh sách player (phân trang) |
| `GET` | `/api/user/{userId}` | Chi tiết user theo ID |
| `POST` | `/api/user` | Admin tạo user |
| `PUT` | `/api/user/{userId}` | Admin cập nhật user |
| `POST` | `/api/user/{userId}/ban` | Cấm user |
| `POST` | `/api/user/{userId}/unban` | Bỏ cấm user |

---

### `ItemsController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/items` | Tạo item |
| `PUT` | `/api/items/{id}` | Cập nhật item |
| `DELETE` | `/api/items/{id}` | Xóa item (soft delete) |

**Public (không yêu cầu Admin/SuperAdmin):**

| Method | Route | Ghi chú |
|--------|-------|---------|
| `GET` | `/api/items` | Không có `[Authorize]` |
| `GET` | `/api/items/{id}` | Không có `[Authorize]` |

---

### `DecorsController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/decors` | Tạo decor |
| `PUT` | `/api/decors/{id}` | Cập nhật decor |
| `DELETE` | `/api/decors/{id}` | Xóa decor |

**Public:**

| Method | Route | Ghi chú |
|--------|-------|---------|
| `GET` | `/api/decors` | Không có `[Authorize]` |
| `GET` | `/api/decors/{id}` | Không có `[Authorize]` |

---

### `SynergiesController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/synergies` | Tạo synergy |
| `PUT` | `/api/synergies/{id}` | Cập nhật synergy |
| `DELETE` | `/api/synergies/{id}` | Xóa synergy |

**Public:**

| Method | Route | Ghi chú |
|--------|-------|---------|
| `GET` | `/api/synergies` | Không có `[Authorize]` |
| `GET` | `/api/synergies/{id}` | Không có `[Authorize]` |

---

### `FlowerTemplatesController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/flowertemplates` | Tạo mẫu hoa |
| `PUT` | `/api/flowertemplates/{id}` | Cập nhật mẫu hoa |
| `DELETE` | `/api/flowertemplates/{id}` | Xóa mẫu hoa |

**Public:**

| Method | Route | Ghi chú |
|--------|-------|---------|
| `GET` | `/api/flowertemplates` | Không có `[Authorize]` |
| `GET` | `/api/flowertemplates/{id}` | Không có `[Authorize]` |

---

## API không thuộc Admin/SuperAdmin (đối chiếu)

### Public — `AuthController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `POST` | `/api/auth/login` | Đăng nhập |
| `POST` | `/api/auth/register` | Đăng ký |
| `POST` | `/api/auth/refresh-token` | Làm mới token |

### Chỉ `Player` — `AuthController`

| Method | Route | Mô tả |
|--------|-------|--------|
| `GET` | `/api/auth/profile` | Lấy thông tin cá nhân |
| `PUT` | `/api/auth/profile` | Cập nhật thông tin cá nhân |
| `PUT` | `/api/auth/change-password` | Đổi mật khẩu |

---


## Danh sách nhanh — 19 endpoint Admin/SuperAdmin

```
POST   /api/apiconfigs
GET    /api/user
GET    /api/user/{userId}
POST   /api/user
PUT    /api/user/{userId}
POST   /api/user/{userId}/ban
POST   /api/user/{userId}/unban
POST   /api/items
PUT    /api/items/{id}
DELETE /api/items/{id}
POST   /api/decors
PUT    /api/decors/{id}
DELETE /api/decors/{id}
POST   /api/synergies
PUT    /api/synergies/{id}
DELETE /api/synergies/{id}
POST   /api/flowertemplates
PUT    /api/flowertemplates/{id}
DELETE /api/flowertemplates/{id}
```
