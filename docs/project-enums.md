# Thống kê Enum trong eco-backend

Tài liệu liệt kê các `enum` định nghĩa trong **Domain**
*Vị trí mã nguồn: `Domain/Enums/`*

---

## Tổng quan


| Enum                 | File                    | Số giá trị | Lưu DB   | Có API / logic hiện tại             |
| -------------------- | ----------------------- | ---------- | -------- | ----------------------------------- |
| `UserRole`           | `UserRole.cs`           | 3          | `string` | ✅ Auth, phân quyền, user management |
| `ItemType`           | `ItemType.cs`           | 3          | `string` | ✅ CRUD Item, filter GetAll          |
| `FocusSessionStatus` | `FocusSessionStatus.cs` | 3          | `string` |                                     |
| `PaymentOrderStatus` | `PaymentOrderStatus.cs` | 4          | `string` | ✅ Coin top-up, webhook processing   |


---

## 1. `UserRole`

**Namespace:** `Domain.Enums`  
**Entity:** `User.Role`  
**Mặc định:** `Player`


| Giá trị      | Giá trị số (C#) | Lưu PostgreSQL | Mô tả                                |
| ------------ | --------------- | -------------- | ------------------------------------ |
| `Player`     | 0               | `"Player"`     | Người chơi — đăng ký, login, profile |
| `Admin`      | 1               | `"Admin"`      | Quản trị                             |
| `SuperAdmin` | 2               | `"SuperAdmin"` | Quản trị cấp cao                     |


---

## 2. `ItemType`

**Namespace:** `Domain.Enums`  
**Entity:** `Item.Type`  
**Mặc định (constructor):** `WATER`


| Giá trị      | Giá trị số (C#) | Lưu PostgreSQL | Ghi chú trong code |
| ------------ | --------------- | -------------- | ------------------ |
| `WATER`      | 0               | `"WATER"`      | Bình tưới / nước   |
| `FERTILIZER` | 1               | `"FERTILIZER"` | Phân bón           |
| `PESTICIDE`  | 2               | `"PESTICIDE"`  | Thuốc trừ sâu      |


**Message lỗi validation:** `Constant.Validation.InvalidItemType` — *"Loại vật phẩm không hợp lệ."*

---

## 3. `FocusSessionStatus`

**Namespace:** `Domain.Enums`  
**Entity:** `FocusSession.Status`  
**Mặc định:** `IN_PROGRESS`


| Giá trị       | Giá trị số (C#) | Lưu PostgreSQL  | Ý nghĩa (theo tên)       |
| ------------- | --------------- | --------------- | ------------------------ |
| `IN_PROGRESS` | 0               | `"IN_PROGRESS"` | Phiên focus đang diễn ra |
| `COMPLETED`   | 1               | `"COMPLETED"`   | Hoàn thành               |
| `FAILED`      | 2               | `"FAILED"`      | Thất bại / hủy           |


---

## 4. `PaymentOrderStatus`

**Namespace:** `Domain.Enums`  
**Entity:** `PaymentOrder.Status`  
**Mặc định:** `Pending`


| Giá trị     | Giá trị số (C#) | Lưu PostgreSQL | Mô tả                                          |
| ----------- | --------------- | -------------- | ---------------------------------------------- |
| `Pending`   | 0               | `"Pending"`    | Đơn hàng đang chờ thanh toán qua PayOS         |
| `Paid`      | 1               | `"Paid"`       | Thanh toán thành công, tiền đã cộng vào User   |
| `Cancelled` | 2               | `"Cancelled"`  | Người dùng huỷ đơn hàng                        |
| `Expired`   | 3               | `"Expired"`    | Đơn hàng hết hạn (15 phút), không thanh toán   |


