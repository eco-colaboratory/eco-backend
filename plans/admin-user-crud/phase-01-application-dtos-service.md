# Phase 01: Application — DTOs, Service, Mapper, Constants

**Phụ thuộc:** `User` entity, `UserInventory` entity, `IUnitOfWork`, `IUserRepository`, `PasswordHasher`, `AutoMapper`, `Constant.cs` (đã có)  
**Mục tiêu:** Toàn bộ business logic cho admin create và admin partial-update user; không chạm vào API layer.

---

## 1. Constant messages mới

**File:** `Application/Helpers/Constant.cs`

**Tái sử dụng constant đã có** (không tạo trùng):

| Mục đích | Constant hiện có |
|----------|------------------|
| Email hoặc Username bắt buộc (validator) | `Constant.Validation.EmailOrUsernameRequired` |
| Email trùng | `Constant.Error.EmailAlreadyInUse` |
| Username trùng | `Constant.Error.UsernameAlreadyInUse` |
| User không tồn tại | `Constant.Error.UserNotFound` |
| FirstName/LastName/Password required | `Constant.Validation.FirstNameRequired`, `LastNameRequired`, `PasswordRequired` |

**Chỉ thêm mới** vào nested class tương ứng:

- `Constant.Success.UserCreated` — "Tạo người dùng thành công."
- `Constant.Success.UserUpdated` — "Cập nhật người dùng thành công."
- `Constant.Error.FailedToCreateUser` — "Tạo người dùng thất bại."
- `Constant.Error.FailedToUpdateUser` — "Cập nhật người dùng thất bại."
- `Constant.Error.CannotUpdateNonPlayerUser` — "Chỉ có thể cập nhật người dùng có vai trò Player."
- `Constant.Validation.CurrencyGreaterThanOrEqualZero` — "Currency phải lớn hơn hoặc bằng 0."
- `Constant.Validation.LevelGreaterThanOrEqualZero` — "Level phải lớn hơn hoặc bằng 0."

## Checklist

- [ ] Tất cả constant compile được, không trùng key với constant cũ

---

## 2. `AdminCreateUserRequest`

**Path:** `Application/DTOs/User/AdminCreateUserRequest.cs`

| Field | Type | Ghi chú |
|-------|------|---------|
| `FirstName` | `string` | Required |
| `LastName` | `string` | Required |
| `Email` | `string?` | Nullable — ít nhất Email hoặc UserName |
| `UserName` | `string?` | Nullable |
| `Password` | `string` | Required |
| `Currency` | `int?` | Nullable, default `0` nếu null |
| `Level` | `int?` | Nullable, default `0` nếu null |

**Không có** `Role` field — luôn gán `Player` trong service.

## Checklist

- [ ] File tạo đúng namespace `Application.DTOs.User`
- [ ] Không kế thừa / reuse `RegisterRequest`

---

## 3. `AdminUpdateUserRequest`

**Path:** `Application/DTOs/User/AdminUpdateUserRequest.cs`

Tất cả field đều **nullable** — partial update PATCH-style:

| Field | Type | Ghi chú |
|-------|------|---------|
| `FirstName` | `string?` | Null hoặc `""` = bỏ qua |
| `LastName` | `string?` | Null hoặc `""` = bỏ qua |
| `Email` | `string?` | Null hoặc `""` = bỏ qua |
| `UserName` | `string?` | Null hoặc `""` = bỏ qua |
| `Password` | `string?` | Null hoặc `""` = bỏ qua |
| `Currency` | `int?` | Null = bỏ qua |
| `Level` | `int?` | Null = bỏ qua |

## Checklist

- [ ] Tất cả property nullable, không có giá trị default bắt buộc
- [ ] Không có `Role` field

---

## 4. `IUserService` — thêm method signatures

**File:** `Application/Interfaces/IUserService.cs`

Thêm hai method vào interface (giữ nguyên các method đang có):

```
Task<(ApiResponse<UserDto>?, ApiError?)> AdminCreateUserAsync(AdminCreateUserRequest request);
Task<(ApiResponse<UserDto>?, ApiError?)> AdminUpdateUserAsync(string userId, AdminUpdateUserRequest request);
```

## Checklist

- [ ] Interface compile, không breaking change method cũ

---

## 5. `UserService` — implement hai method mới

**File:** `Application/Services/UserService.cs`

### 5a. Private helper: duplicate check

Tách logic kiểm tra email/username trùng ra **một private method** dùng chung cho cả create và update:

- Nhận: email muốn dùng, username muốn dùng, `Guid? excludeUserId` (null khi create, có giá trị khi update để bỏ qua chính user đó)
- Trả về: `ApiError?` (null nếu không trùng)
- Lần lượt kiểm tra email (nếu được cung cấp), rồi username (nếu được cung cấp) qua `IUserRepository`
- Return `ApiError.Create(400, Constant.Error.EmailAlreadyInUse)` hoặc `Constant.Error.UsernameAlreadyInUse` ngay khi phát hiện trùng

### 5b. `AdminCreateUserAsync`

Luồng:

1. Gọi duplicate check helper (excludeUserId = null).
2. Nếu có error → return error ngay.
3. Hash password bằng `PasswordHasher.HashPassword`.
4. Map `AdminCreateUserRequest` → `User` qua `_mapper` (role không map — gán tường minh `UserRole.Player`).
5. Gán tường minh: `user.Level = request.Level ?? 0`, `user.Currency = request.Currency ?? 0`.
6. Khởi tạo `UserInventory` mới, gán vào `user.UserInventory` (navigation property — EF sẽ insert cùng transaction).
7. `BeginTransactionAsync()` → `_unitOfWork.Users.AddAsync(user)` → `CommitAsync()`.
8. Nếu `result > 0` → return `ApiResponse<UserDto>.Create(...)` với message `Constant.Success.UserCreated`.
9. Else → return `ApiError.Create(500, Constant.Error.FailedToCreateUser)`.

> **Lưu ý Level default:** Luôn gán `Level = request.Level ?? 0`, không dựa vào entity default (`Level = 1`).

### 5c. `AdminUpdateUserAsync`

Luồng:

1. `GetByIdAsync(userId)` → nếu null return `ApiError.Create(404, Constant.Error.UserNotFound)`.
2. Nếu `user.Role != UserRole.Player` → return `ApiError.Create(403, Constant.Error.CannotUpdateNonPlayerUser)`.
3. Xác định email/username mới muốn dùng (nếu request field != null và != "").
4. Gọi duplicate check helper với `excludeUserId = userId`.
5. Nếu có error → return error ngay.
6. Áp dụng partial update (theo `ItemService.UpdateItemAsync` pattern):
   - `FirstName`, `LastName`, `Email`, `UserName`: nếu không null, không rỗng, và khác giá trị hiện tại → cập nhật.
   - `Password`: nếu không null, không rỗng **và** `!PasswordHasher.VerifyPassword(request.Password, user.HashedPassword)` → hash mới bằng `PasswordHasher.HashPassword` rồi gán. **Không** so sánh chuỗi hash sau khi hash lại.
   - `Currency`, `Level`: nếu `HasValue` và khác giá trị hiện tại → cập nhật.
7. Chỉ gọi `Update` + `CommitAsync` nếu có ít nhất một field thay đổi (`isUpdated` flag).
8. Return `ApiResponse<UserDto>` với `Constant.Success.UserUpdated` hoặc `ApiError`.

> **Known gap — TODO comment:** Khi admin đổi password, refresh token cũ không bị invalidate. Thêm `// TODO: invalidate user refresh tokens when password changed by admin`.

## Checklist

- [ ] `AdminCreateUserAsync` tạo `UserInventory` navigation property trong cùng transaction
- [ ] Level gán tường minh `request.Level ?? 0` (không dựa entity default)
- [ ] Currency gán tường minh `request.Currency ?? 0`
- [ ] Role luôn `UserRole.Player`, không nhận từ request
- [ ] Duplicate check helper dùng `excludeUserId` đúng cho cả create (null) và update (userId)
- [ ] Partial update: empty string không ghi đè
- [ ] Partial update: chỉ ghi nếu giá trị khác hiện tại
- [ ] Role guard: chỉ update user `Role == Player`
- [ ] Password update dùng `VerifyPassword`, không so sánh hash string
- [ ] Cả hai method trả tuple `(ApiResponse<UserDto>?, ApiError?)`

---

## 6. AutoMapper — `MappingProfile.cs`

**File:** `Application/Mapper/MappingProfile.cs`

Thêm mapping:

- `AdminCreateUserRequest` → `User`:
  - `ForMember(dest => dest.HashedPassword, ...)` — **bỏ qua** (service tự set sau khi hash)
  - `ForMember(dest => dest.Role, ...)` — **bỏ qua** (service gán `Player`)
  - `ForMember(dest => dest.Level, ...)` — **bỏ qua** (service gán `request.Level ?? 0`)
  - `ForMember(dest => dest.Currency, ...)` — **bỏ qua** (service gán `request.Currency ?? 0`)
  - Các field còn lại (`FirstName`, `LastName`, `Email`, `Username` ← `UserName`) map thẳng

> `AdminUpdateUserRequest` **không cần** AutoMapper map (partial update dùng manual assignment).

## Checklist

- [ ] Mapping compile, không `Unmapped member` exception khi chạy
- [ ] `HashedPassword`, `Role`, `Level`, `Currency` explicit ignore trong map
- [ ] `UserName` (request) → `Username` (entity) map đúng nếu tên khác nhau
