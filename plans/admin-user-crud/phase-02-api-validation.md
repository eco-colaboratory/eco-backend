# Phase 02: API — Validators & Controller Endpoints

**Phụ thuộc:** Phase 01 hoàn thành (DTOs, `IUserService`, `UserService`)  
**Mục tiêu:** Validator FluentValidation cho hai request + hai action mới trong `UserController`.

---

## 1. `AdminCreateUserValidator`

**Path:** `API/FluentValidation/AdminCreateUserValidator.cs`

Kế thừa `AbstractValidator<AdminCreateUserRequest>`.

| Rule | Điều kiện |
|------|-----------|
| `FirstName` | `NotEmpty()` |
| `LastName` | `NotEmpty()` |
| `Password` | `NotEmpty()` |
| Email OR UserName | Custom rule — ít nhất một không null/rỗng. Message: `Constant.Validation.EmailOrUsernameRequired` |
| `Currency` (nếu có) | `GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.CurrencyGreaterThanOrEqualZero)` |
| `Level` (nếu có) | `GreaterThanOrEqualTo(0).WithMessage(Constant.Validation.LevelGreaterThanOrEqualZero)` |

**Tham chiếu pattern:** `AddApiConfigValidator`, `RegisterValidator` trong codebase.

## Checklist

- [ ] `FirstName` / `LastName` / `Password` fail khi empty → `400`
- [ ] Cả `Email` và `UserName` null → `400` với message đúng
- [ ] Chỉ `Email` (không `UserName`) → pass validation
- [ ] Chỉ `UserName` (không `Email`) → pass validation
- [ ] `Currency: -1` → `400`
- [ ] `Level: -5` → `400`
- [ ] `Currency: null` → pass (optional)
- [ ] `Level: 0` → pass

---

## 2. `AdminUpdateUserValidator`

**Path:** `API/FluentValidation/AdminUpdateUserValidator.cs`

Kế thừa `AbstractValidator<AdminUpdateUserRequest>`.

Tất cả field optional — validator chỉ kiểm tra **nếu được cung cấp**:

| Rule | Điều kiện |
|------|-----------|
| `Currency` (nếu có) | `GreaterThanOrEqualTo(0)` khi `Currency != null` |
| `Level` (nếu có) | `GreaterThanOrEqualTo(0)` khi `Level != null` |

> Không cần validate string field (empty string = no-op, không phải error). Không cần validate email format (tùy team — có thể thêm `EmailAddress()` khi `Email` không null).

## Checklist

- [ ] Body hoàn toàn rỗng `{}` → pass validation (không error)
- [ ] `currency: -1` → `400`
- [ ] `level: -3` → `400`
- [ ] `currency: 0` → pass
- [ ] `level: null` → pass

---

## 3. `UserController` — thêm hai action

**File:** `API/Controllers/UserController.cs`

Controller đã có `[Authorize]` + `[Route("api/[controller]")]`. Thêm hai action sau:

### 3a. `POST /api/user` — Admin tạo user

```
[HttpPost]
[Authorize(Roles = "Admin,SuperAdmin")]
[ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
[ProducesResponseType(typeof(ApiError), 400)]
[ProducesResponseType(401)]
[ProducesResponseType(403)]
[ProducesResponseType(typeof(ApiError), 500)]
public async Task<IActionResult> AdminCreateUser([FromBody] AdminCreateUserRequest request)
```

### 3b. `PUT /api/user/{userId}` — Admin partial-update user

```
[HttpPut("{userId}")]
[Authorize(Roles = "Admin,SuperAdmin")]
[ProducesResponseType(typeof(ApiResponse<UserDto>), 200)]
[ProducesResponseType(typeof(ApiError), 400)]
[ProducesResponseType(401)]
[ProducesResponseType(403)]
[ProducesResponseType(typeof(ApiError), 404)]
[ProducesResponseType(typeof(ApiError), 500)]
public async Task<IActionResult> AdminUpdateUser(string userId, [FromBody] AdminUpdateUserRequest request)
```

> Giữ `string userId` + `Guid.TryParse` trong service (giống `GetUserByIdAsync`, `BanUserAsync`) — không đổi convention controller hiện có.

## Checklist

- [ ] `POST /api/user` endpoint xuất hiện trong Swagger
- [ ] `PUT /api/user/{userId}` endpoint xuất hiện trong Swagger
- [ ] `[ProducesResponseType]` đủ cho 200, 400, 401, 403, 404 (update), 500
- [ ] Không thay đổi / xóa action cũ trong controller
- [ ] FluentValidation auto-trigger trước action (không cần gọi `Validate` thủ công)
