# Player API — Gift Code (FE Integration Guide)

Endpoint duy nhất cho client (app Godot, hoặc web FE nếu có) gọi để người chơi nhập mã quà tặng và nhận thưởng (currency, item, flower seed, decor).

---

## Authentication

Yêu cầu JWT Bearer token của user đã login (role bất kỳ, không cần Admin):

```
Authorization: Bearer <accessToken>
```

Lấy token qua `POST /api/auth/login`. Thiếu token → `401 Unauthorized`.

---

## Response envelope

**Thành công** — `ApiResponse<GiftCodeRedeemResultDto>`:

```json
{
  "isSuccess": true,
  "message": "Đổi quà thành công.",
  "data": { /* GiftCodeRedeemResultDto */ },
  "metaData": null
}
```

**Lỗi** — `ApiError`:

```json
{
  "status": false,
  "code": 409,
  "message": "Bạn đã đổi gift code này rồi.",
  "data": null
}
```

> Field lỗi là `code` (HTTP status lặp lại trong body) + `message` (tiếng Việt, hiển thị trực tiếp được). Không có `errorCode` enum riêng — FE match theo `code` + nội dung `message`.

---

## POST /api/gift-codes/redeem

### Request

```json
POST /api/gift-codes/redeem
{
  "code": "summer2026"
}
```

| Field | Type | Required | Note |
|-------|------|----------|------|
| `code` | string | yes | BE tự `Trim().ToUpperInvariant()` — gửi nguyên văn người dùng nhập, không cần FE chuẩn hoá trước |

### Response — 200 OK

```json
{
  "isSuccess": true,
  "message": "Đổi quà thành công.",
  "data": {
    "newCurrencyTotal": 1500,
    "grantedRewards": [
      { "rewardType": 0, "refId": null, "quantity": 500 },
      { "rewardType": 1, "refId": "11111111-1111-1111-1111-111111111111", "quantity": 2 }
    ]
  },
  "metaData": null
}
```

| Field | Type | Note |
|-------|------|------|
| `newCurrencyTotal` | int | Tổng currency của user **sau** khi cộng thưởng — FE set trực tiếp vào local state, không tự cộng dồn |
| `grantedRewards` | array | Danh sách phần thưởng đã cấp trong lượt redeem này |
| `grantedRewards[].rewardType` | int enum | `0`=Currency, `1`=Item, `2`=FlowerSeed, `3`=Decor |
| `grantedRewards[].refId` | uuid? | `null` cho `Currency`; trỏ tới `Items`/`FlowerTemplates`/`Decors` cho 3 loại còn lại |
| `grantedRewards[].quantity` | int | Số lượng cấp |

> **Không có tên hiển thị** (`name`/`itemName`) trong response — chỉ `rewardType` + `refId` + `quantity`. Nếu FE cần hiển thị tên cụ thể (vd "Hạt giống Hồng x2"), phải tự lookup `refId` qua catalog item/seed/decor đã có sẵn ở client, hoặc tổng hợp theo nhóm loại (cách Godot client hiện đang làm — xem [Godot client reference](#godot-client-reference)).

### Lỗi có thể gặp

| HTTP | Message | Khi nào |
|------|---------|---------|
| 400 | `ID người dùng không hợp lệ.` | Token không hợp lệ / thiếu claim `id` |
| 400 | `Gift code không còn hoạt động.` | Code tồn tại nhưng admin đã tắt (`isActive=false`) |
| 400 | `Gift code đã hết hạn.` | `expiryDate` đã qua |
| 401 | — | Thiếu/sai JWT (middleware chặn trước khi vào controller) |
| 404 | `Không tìm thấy gift code.` | Code không tồn tại (kể cả sai chính tả, vì so khớp tuyệt đối sau chuẩn hoá) |
| 409 | `Bạn đã đổi gift code này rồi.` | User này đã redeem code này trước đó |
| 409 | `Gift code đã hết lượt sử dụng.` | `usageLimit` đã đạt, không còn suất |
| 409 | `Xảy ra xung đột khi đổi gift code. Vui lòng thử lại.` | Conflict đồng thời (nhiều người redeem cùng lúc) vượt quá số lần retry nội bộ của BE — **hiếm**, FE nên cho phép người dùng bấm lại |

```json
{ "status": false, "code": 404, "message": "Không tìm thấy gift code.", "data": null }
```
```json
{ "status": false, "code": 409, "message": "Bạn đã đổi gift code này rồi.", "data": null }
```
```json
{ "status": false, "code": 409, "message": "Gift code đã hết lượt sử dụng.", "data": null }
```

---

## Idempotency / mất kết nối giữa lúc redeem

Redeem không phải idempotent theo nghĩa "gọi lại an toàn luôn" — nhưng vì có unique constraint `(UserId, GiftCodeId)`, gọi lại **cùng code** sau khi mất mạng giữa chừng là an toàn:

- Nếu lượt trước đó đã commit thành công ở BE trước khi response về tới client → gọi lại sẽ nhận `409 Bạn đã đổi gift code này rồi.` (không bị cấp thưởng 2 lần).
- Nếu lượt trước chưa commit → gọi lại redeem bình thường.

**Khuyến nghị FE**: khi gặp lỗi network/timeout ngay sau khi bấm redeem, đừng tự rollback UI lạc quan (nếu có) — refetch lại profile/inventory từ server để đồng bộ trạng thái thật, thay vì coi request là "chưa xảy ra". Đây chính là cách `GiftCodeManager.gd` (Godot client) xử lý — xem `resync_after_network_error()`.

---

## Race condition / concurrent redeem

Có 2 lớp bảo vệ ở BE khi nhiều người (hoặc nhiều tab/thiết bị của cùng 1 người) redeem cùng lúc:

1. **Quota race** (`usageLimit`): `GiftCode.TimesUsed` có concurrency token — 2 request tranh suất cuối, 1 thắng, 1 thua sẽ tự retry tối đa 5 lần và re-check quota mới nhất; nếu hết suất sau retry → `409 Gift code đã hết lượt sử dụng.`
2. **Double-claim cùng user**: DB có unique index `(UserId, GiftCodeId)` — dù race qua được check ban đầu, insert trùng sẽ bị chặn ở DB và map về `409 Bạn đã đổi gift code này rồi.`

FE không cần tự debounce gọi API (BE đã chống được double-submit ở mức dữ liệu), nhưng **nên disable nút Redeem trong lúc request đang chạy** để tránh double-submit gây trải nghiệm xấu (loading 2 lần, 2 toast lỗi...) — không phải vì BE thiếu bảo vệ.

---

## Code normalization

`code` được chuẩn hoá `Trim().ToUpperInvariant()` ở BE khi redeem (và khi admin tạo) — FE gửi nguyên văn người dùng nhập (có thể có khoảng trắng, chữ thường), không cần tự uppercase trước khi gửi.

---

## Godot client reference

Implementation tham khảo trong app Godot (cùng repo `flow-flora-godot`):

- `autoloads/GiftCodeManager.gd` — gọi `/api/gift-codes/redeem`, áp `newCurrencyTotal` vào `UserManager`, cộng item vào `InventoryManager` theo `grantedRewards`, tổng hợp summary hiển thị qua `Toast.show_message()`.
- `scenes/ui/components/dialog/GiftCodeRedeemDialog.gd` — dialog nhập mã, disable nút trong lúc đang redeem, đóng ngay khi thành công (Toast lo phần thông báo thưởng).

---

## Curl example

```bash
# Login lấy token
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"player1","password":"123456"}'

# Redeem
curl -X POST http://localhost:5000/api/gift-codes/redeem \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"code":"summer2026"}'

# Redeem lại cùng code -> 409 AlreadyRedeemed
curl -X POST http://localhost:5000/api/gift-codes/redeem \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"code":"summer2026"}'
```

---

## Testing checklist

- [ ] Redeem không có token → 401
- [ ] Redeem code không tồn tại → 404 `GiftCodeNotFound`
- [ ] Redeem code đã bị admin PATCH `isActive: false` → 400 `Gift code không còn hoạt động.`
- [ ] Redeem code đã hết hạn (`expiryDate` quá khứ) → 400 `Gift code đã hết hạn.`
- [ ] Redeem 2 lần liên tiếp cùng code, cùng user → lần 2 trả 409 `GiftCodeAlreadyRedeemed`
- [ ] Redeem code đã đạt `usageLimit` → 409 `GiftCodeQuotaExceeded`
- [ ] Redeem code chữ thường có khoảng trắng (` summer2026 `) → vẫn match được code `SUMMER2026` đã tạo
- [ ] Sau redeem thành công, gọi lại `GET` profile → `currency` khớp với `newCurrencyTotal` trả về
- [ ] Sau redeem reward `Item`/`FlowerSeed`/`Decor` → inventory user có thêm đúng số lượng tương ứng với `refId`
