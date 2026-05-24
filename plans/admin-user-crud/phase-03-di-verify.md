# Phase 03: DI Registration, Build Verify & Swagger Test

**Phụ thuộc:** Phase 01 + 02 hoàn thành  
**Mục tiêu:** Đăng ký validator mới vào DI container, build solution thành công, smoke-test qua Swagger.

---

## 1. `Program.cs` — đăng ký validators

**File:** `API/Program.cs`

`IUserService`, `UserRepository`, `IUserRepository` đã đăng ký từ trước — **không cần đăng ký lại**.

Chỉ thêm hai validator mới vào DI (thêm gần các `AddTransient<IValidator<...>>` hiện có):

```csharp
builder.Services.AddTransient<IValidator<AdminCreateUserRequest>, AdminCreateUserValidator>();
builder.Services.AddTransient<IValidator<AdminUpdateUserRequest>, AdminUpdateUserValidator>();
```

> Nếu dự án dùng `AddValidatorsFromAssembly` scan tự động, kiểm tra xem validator có được pick up không — nếu có thì **bỏ qua** bước thêm thủ công.

## Checklist

- [ ] Hai dòng `AddTransient` validator thêm đúng vị trí (cùng block với validator khác)
- [ ] Không trùng / duplicate registration

---

## 2. Build verify

Chạy từ thư mục solution root:

```bash
dotnet build eco-backend.sln
```

Kỳ vọng:

- `Build succeeded.`
- `0 Error(s)`
- Warning cho phép, nhưng không có warning liên quan đến unresolved type / missing member

## Checklist

- [ ] `dotnet build` pass `0 Error(s)`
- [ ] Không có `CS0246` (type not found), `CS0115` (no member to override), `CS1061` (member not exist)
- [ ] AutoMapper mapping valid (không throw `AutoMapperConfigurationException` lúc startup)

---

## 3. Swagger smoke-test checklist

Chạy API (`dotnet run --project API`) và mở Swagger UI.

### 3a. Kiểm tra endpoint xuất hiện

- [ ] `POST /api/user` có trong Swagger với schema `AdminCreateUserRequest`
- [ ] `PUT /api/user/{userId}` có trong Swagger với schema `AdminUpdateUserRequest`
- [ ] Cả hai hiển thị lock icon (requires auth)

### 3b. POST — tạo user hợp lệ

1. Login Admin → copy JWT → Authorize trong Swagger.
2. `POST /api/user`:
   ```json
   { "firstName": "Test", "lastName": "Admin", "userName": "testadmin01", "password": "Test@1234" }
   ```
3. - [ ] Response `200`, body có `isSuccess: true`, `data.role = "Player"`, `data.level = 0`, `data.currency = 0`
4. - [ ] Kiểm tra DB: bảng `UserInventories` có row tương ứng với `UserId` vừa tạo

### 3c. POST — validation fail cases

- [ ] Thiếu `firstName` → `400` với validation message
- [ ] Thiếu cả `email` và `userName` → `400` với `Constant.Validation.EmailOrUsernameRequired`
- [ ] `currency: -1` → `400`
- [ ] Trùng email/username với user đã tồn tại → `400`

### 3d. PUT — partial update

1. Lấy `userId` từ bước 3b.
2. `PUT /api/user/{userId}`:
   ```json
   { "firstName": "Updated" }
   ```
3. - [ ] Response `200`, `data.firstName = "Updated"`, `data.lastName` giữ nguyên, các field khác không đổi
4. `PUT /api/users/{userId}`:
   ```json
   { "currency": 500 }
   ```
5. - [ ] Response `200`, `data.currency = 500`

### 3e. Auth fail cases

- [ ] Gọi không có token → `401`
- [ ] Gọi bằng JWT của user role `Player` → `403`
- [ ] `PUT` với `userId` không tồn tại → `404`

---

## 4. Ghi chú sau verify

Sau khi tất cả checklist pass, cập nhật `plan.md`:

- Đổi `Status: 🟡 Planned` → `Status: ✅ Implemented`
- Thêm dòng note vào `Session Notes` (nếu có section đó)
