# Plan: Admin User CRUD (Create + Partial Update)

**Mode:** `--hard`  
**Phạm vi:** `POST /api/user` (admin tạo user) và `PUT /api/user/{userId}` (admin partial-update user) + sửa Register tạo UserInventory  
**Trạng thái:** ✅ Implemented

## Session Notes
<!-- Updated by cook automatically — do not edit manually -->

**Last active:** 2026-05-23
**Phase in progress:** complete
**Status:** All 3 phases implemented; build verified

### Decisions made this session
- Level mặc định khi create = **1** (không phải 0)
- Update chỉ cho user `Role == Player`
- Validate email khi update (FluentValidation)
- Body rỗng / không có field thay đổi → `400` `Constant.Error.NoChangesToUpdate`
- Register + AdminCreate đều gọi `AttachUserInventory()` trong cùng transaction

### Next immediate action
- Manual Swagger test với Admin JWT

---

## Mục tiêu

Cho phép **Admin** và **SuperAdmin** tạo user mới (kèm UserInventory trong cùng transaction) và cập nhật một phần thông tin user (chỉ update field được cấp VÀ khác giá trị hiện tại).

---

## Kiến trúc áp dụng

```mermaid
flowchart LR
    Client -->|POST /api/user| UserController
    Client -->|PUT /api/user/{id}| UserController
    UserController --> AdminCreateUserValidator
    UserController --> AdminUpdateUserValidator
    UserController --> IUserService
    IUserService -->|AdminCreateUserAsync| UserService
    IUserService -->|AdminUpdateUserAsync| UserService
    UserService --> IUnitOfWork
    IUnitOfWork --> IUserRepository
    IUserRepository --> AppDbContext
    UserService -->|HashPassword| PasswordHasher
    UserService -->|Map Request→Entity| AutoMapper

    subgraph Create flow
        UserService -->|navigation prop| UserInventory
    end
```

| Layer | Trách nhiệm |
|-------|-------------|
| **API** | Controller endpoints, `[Authorize(Roles="Admin,SuperAdmin")]`, FluentValidation |
| **Application** | `AdminCreateUserRequest`, `AdminUpdateUserRequest`, `IUserService` + `UserService`, AutoMapper, Constant messages |
| **Domain** | `User` entity (đã có), `IUserRepository` (đã có) |
| **Infrastructure** | `UserRepository`, `UnitOfWork` (đã có) — không cần sửa |

---

## API Contracts

### POST /api/user

| Thuộc tính | Giá trị |
|------------|---------|
| Method / path | `POST /api/user` |
| Auth | Bearer JWT, role `Admin` hoặc `SuperAdmin` |
| Body | `AdminCreateUserRequest` |
| Success | `200` + `ApiResponse<UserDto>` |
| Validation fail | `400` + `ApiError` |
| Unauthenticated / forbidden | `401` / `403` |
| Duplicate email/username | `400` + `ApiError` (dùng `Constant.Error.EmailAlreadyInUse` / `UsernameAlreadyInUse` — giống Register) |
| DB fail | `500` + `ApiError` |

**Request body:**
```json
{
  "firstName": "Nguyen",
  "lastName": "An",
  "email": "an@example.com",
  "userName": "nguyenan",
  "password": "Secret@123",
  "currency": 100,
  "level": 2
}
```

**Response data (`UserDto`):** `id`, `email`, `username`, `firstName`, `lastName`, `role`, `currency`, `level`, `isBanned`

---

### PUT /api/user/{userId}

| Thuộc tính | Giá trị |
|------------|---------|
| Method / path | `PUT /api/user/{userId}` |
| Auth | Bearer JWT, role `Admin` hoặc `SuperAdmin` |
| Body | `AdminUpdateUserRequest` |
| Success | `200` + `ApiResponse<UserDto>` |
| Validation fail | `400` + `ApiError` |
| User not found | `404` + `ApiError` |
| Duplicate email/username | `400` + `ApiError` (dùng `Constant.Error.EmailAlreadyInUse` / `UsernameAlreadyInUse` — giống Register) |
| DB fail | `500` + `ApiError` |

**Request body (tất cả nullable — partial update):**
```json
{
  "firstName": "An",
  "lastName": null,
  "email": "new@example.com",
  "userName": null,
  "password": null,
  "currency": null,
  "level": null
}
```

---

## Quy tắc nghiệp vụ

1. **Create — Required fields:** `FirstName`, `LastName`, `Password` bắt buộc.
2. **Create — Email OR UserName:** ít nhất một trong hai phải được cung cấp.
3. **Create — Currency / Level:** optional; `Currency` default `0`, `Level` default `1` nếu bỏ qua; nếu cung cấp phải `>= 0`.
4. **Create — Role:** không nhận từ client, luôn gán `UserRole.Player`.
5. **Create — UserInventory:** tạo kèm `UserInventory` (navigation property) trong cùng transaction; nếu thiếu sẽ vi phạm FK.
6. **Create — Level default:** `Level = request.Level ?? 1`.
7. **Partial update — chỉ cập nhật** nếu field được cung cấp (khác `null`) VÀ giá trị khác giá trị hiện tại (theo `ItemService.UpdateItemAsync` pattern).
8. **Partial update — empty string:** chuỗi rỗng (`""`) = không cập nhật.
9. **Partial update — không có thay đổi:** body rỗng hoặc mọi field giống hiện tại → `400` `NoChangesToUpdate`.
10. **Partial update — validate email** khi `Email` được cung cấp (FluentValidation).
11. **Duplicate check:** email và username unique; private helper dùng chung Register / create / update.
12. **Password:** hash bằng `PasswordHasher.HashPassword`; update dùng `VerifyPassword` trước khi hash lại.
13. **Role guard (update):** chỉ update user `Role == Player`.
14. **UserInventory:** Register và AdminCreate đều gán `user.UserInventory = new UserInventory()` trong cùng transaction.

---

## Phases

| Phase | File | Nội dung |
|-------|------|----------|
| 1 | [phase-01-application-dtos-service.md](./phase-01-application-dtos-service.md) | DTOs, Constant messages, IUserService methods, UserService impl | ✅ |
| 2 | [phase-02-api-validation.md](./phase-02-api-validation.md) | FluentValidation validators, UserController endpoints | ✅ |
| 3 | [phase-03-di-verify.md](./phase-03-di-verify.md) | Program.cs DI, dotnet build | ✅ |

---

## Files tạo / sửa

**Tạo mới**

- `Application/DTOs/User/AdminCreateUserRequest.cs`
- `Application/DTOs/User/AdminUpdateUserRequest.cs`
- `API/FluentValidation/AdminCreateUserValidator.cs`
- `API/FluentValidation/AdminUpdateUserValidator.cs`

**Sửa**

- `Application/Interfaces/IUserService.cs` — thêm `AdminCreateUserAsync`, `AdminUpdateUserAsync`
- `Application/Services/UserService.cs` — implement hai method + private duplicate check helper
- `Application/Mapper/MappingProfile.cs` — map `AdminCreateUserRequest` → `User`
- `Application/Helpers/Constant.cs` — thêm message constants mới
- `API/Controllers/UserController.cs` — thêm `POST` và `PUT /{userId}` action

---

## Test plan (sau cook)

1. Login Admin → lấy JWT.
2. `POST /api/user` body hợp lệ (email + username) → `200`, `data.role = "Player"`, `data.level = 0`.
3. `POST /api/user` chỉ có `userName` (không email) → `200`.
4. `POST /api/user` thiếu cả `email` và `userName` → `400`.
5. `POST /api/user` `currency: -1` → `400`.
6. `POST /api/user` email/username trùng → `400`.
7. `PUT /api/user/{id}` chỉ truyền `firstName` → chỉ `firstName` thay đổi, các field khác giữ nguyên.
8. `PUT /api/user/{id}` `password` mới → hash lưu đúng (login được bằng password mới).
9. `PUT /api/user/{id}` id không tồn tại → `404`.
10. `PUT /api/user/{id}` target là Admin/SuperAdmin → `403`.
10. Gọi không token hoặc role `Player` → `401` / `403`.
11. `dotnet build` solution pass không warning lỗi.

---

## Risks

| Mức | Rủi ro | Mitigation |
|-----|--------|------------|
| **HIGH** | UserInventory bắt buộc FK — nếu không tạo cùng transaction sẽ lỗi DB | Tạo `new UserInventory()` gán vào `user.UserInventory` trước khi `AddAsync`, commit một lần |
| **HIGH** | Level default conflict (`User.Level = 1` entity vs spec `default 0`) | Service luôn gán tường minh `Level = request.Level ?? 0`, không phụ thuộc entity default |
| **MEDIUM** | Register không tạo UserInventory (bug hiện có) | Admin create sửa đúng; patch Register là task riêng, không chặn feature này |
| **MEDIUM** | Refresh token không invalidate khi đổi password qua admin update | Out of scope v1 — TODO comment trong service |
| **MEDIUM** | Duplicate check race condition (check rồi insert) | Acceptable cho v1 |
| **LOW** | `UserName` casing (entity `Username` vs DTO `UserName`) | Map rõ trong AutoMapper `UserName` → `Username` |

---

## Out of scope

- DELETE / ban user (đã có endpoint ban)
- Admin thay đổi Role của user
- Invalidate refresh token khi admin đổi password
- Pagination cho user list
- Role thay đổi trong update request
