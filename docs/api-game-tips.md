# Game Tips API — Hướng dẫn Frontend

Tài liệu mô tả `GameTipsController` (`API/Controllers/GameTipsController.cs`) — dùng để thiết kế **trang admin quản lý Mẹo Chơi** và hiểu cách game client (Godot) hiển thị dữ liệu.

Base URL: `http://20.40.58.246:5000` (đổi theo môi trường thật)

---

## Tổng quan nghiệp vụ

**Mẹo Chơi** là nội dung hướng dẫn người chơi trong game. Mỗi bản ghi là **một tip độc lập**, không có category lồng nhau.


| Field API   | Ý nghĩa trong UI game                        | Gợi ý UI admin            |
| ----------- | -------------------------------------------- | ------------------------- |
| `title`     | Nhãn **tab** + tiêu đề lớn trong panel       | Input text, max 100 ký tự |
| `content`   | **Một đoạn văn** plain text (không markdown) | Textarea, max 3000 ký tự  |
| `sortOrder` | Thứ tự tab (0 = trái nhất)                   | Input number ≥ 0          |
| `isActive`  | Tip có hiện trong game không                 | Toggle / switch           |
| `isDeleted` | Soft delete — ẩn khỏi game                   | Nút xóa → gọi DELETE      |


**Layout game (tham khảo):**

```
┌─ Mẹo Chơi ─────────────────────── ✕ ┐
│ [Hệ Sinh Thái] [Thu Hoạch] ...      │  ← mỗi tip.title = 1 tab
├─────────────────────────────────────┤
│  Hệ Sinh Thái                       │  ← title (header)
│  Một đoạn văn duy nhất...           │  ← content
└─────────────────────────────────────┘
```

Nhiều tip → nhiều tab. Admin thêm tip mới = thêm tab mới trong game sau khi client fetch lại.

---

## Authentication


| Endpoint                    | Auth                                 |
| --------------------------- | ------------------------------------ |
| `GET /api/gametips`         | **Không cần** (public)               |
| `GET /api/gametips/{id}`    | **Không cần** (public)               |
| `POST /api/gametips`        | JWT — role `Admin` hoặc `SuperAdmin` |
| `PUT /api/gametips/{id}`    | JWT — role `Admin` hoặc `SuperAdmin` |
| `DELETE /api/gametips/{id}` | JWT — role `Admin` hoặc `SuperAdmin` |


Header cho request ghi:

```
Authorization: Bearer <accessToken>
Content-Type: application/json
```

---

## Envelope response

### Thành công (HTTP 200)

```json
{
  "isSuccess": true,
  "message": "Game tips retrieved successfully",
  "data": { },
  "metaData": { "currentPage": 1, "pageSize": 50, "totalItems": 2, "totalPages": 1 }
}
```

- `GET` danh sách: `data` là **array** `GameTipDto[]`, có `metaData` phân trang.
- `GET` theo id / `POST` / `PUT`: `data` là **object** `GameTipDto`, `metaData` thường `null`.
- `DELETE`: `data` là `true` (boolean).

### Lỗi (HTTP 400 / 404 / 500)

```json
{
  "status": false,
  "code": 400,
  "message": "Title is required.",
  "data": null
}
```

**Lưu ý FE:** response lỗi dùng `{ status, code, message }`, không có `isSuccess`. Nên branch theo **HTTP status code**, không chỉ dựa vào `isSuccess`.

---

## Model: `GameTipDto`


| Field       | Type          | Mô tả                                                       |
| ----------- | ------------- | ----------------------------------------------------------- |
| `id`        | string (GUID) | Khóa chính — dùng cho PUT/DELETE                            |
| `title`     | string        | Tiêu đề tab + header                                        |
| `content`   | string        | Nội dung một đoạn                                           |
| `sortOrder` | int           | Thứ tự sắp xếp tab                                          |
| `isActive`  | bool          | `false` → không hiện trên game client (mặc định GET public) |
| `isDeleted` | bool          | `true` → đã soft delete                                     |


---

## Luồng màn hình admin (gợi ý)

1. **Danh sách** — `GET /api/gametips?isDeleted=false&pageSize=100` (có token admin nếu cần xem cả inactive: thêm `isActive=false`).
2. Render bảng/card: `title`, `sortOrder`, trạng thái `isActive`, preview rút gọn `content`.
3. **Tạo mới** — nút "Thêm mẹo" → form → `POST`.
4. **Sửa** — click row → form pre-fill → `PUT /api/gametips/{id}`.
5. **Xóa** — confirm dialog → `DELETE /api/gametips/{id}` (soft delete).
6. **Bật/tắt nhanh** — `PUT` chỉ gửi `{ "isActive": false }`.

Sắp xếp hiển thị danh sách admin: theo `sortOrder` ASC (giống thứ tự tab trong game).

---

## GET /api/gametips

Lấy danh sách tip. Game client và trang admin đều dùng endpoint này.

**Query parameters**


| Param       | Type    | Default | Mô tả                                                       |
| ----------- | ------- | ------- | ----------------------------------------------------------- |
| `isActive`  | bool?   | `true`  | Lọc active. Admin muốn xem tip đang tắt: `isActive=false`   |
| `isDeleted` | bool?   | `false` | Mặc định không trả bản đã xóa                               |
| `search`    | string? | —       | Tìm trong `title` và `content` (không phân biệt hoa thường) |
| `page`      | int     | `1`     | Trang                                                       |
| `pageSize`  | int     | `50`    | Số item/trang                                               |


**Request — game / preview public**

```http
GET /api/gametips
```

**Request — admin xem tất cả (kể cả inactive)**

```http
GET /api/gametips?isActive=&isDeleted=false&pageSize=100
Authorization: Bearer <token>
```

> Gửi `isActive` rỗng hoặc bỏ param nếu service hỗ trợ; nếu không, gọi 2 lần (`isActive=true` + `isActive=false`) hoặc dùng `search` kết hợp filter phía FE sau khi GET với query phù hợp.

**Response 200**

```json
{
  "isSuccess": true,
  "message": "Game tips retrieved successfully",
  "data": [
    {
      "id": "b0000000-0001-4001-8001-000000000001",
      "title": "Hệ Sinh Thái",
      "content": "Vườn của bạn chia thành nhiều zone. Khi trong cùng một zone có từ 2 cây trở lên thuộc cùng nhóm Synergy...",
      "sortOrder": 0,
      "isActive": true,
      "isDeleted": false
    },
    {
      "id": "b0000000-0001-4001-8001-000000000002",
      "title": "Thu Hoạch",
      "content": "Thu hoạch khi cây đạt giai đoạn cuối để nhận hoa và XP.",
      "sortOrder": 1,
      "isActive": true,
      "isDeleted": false
    }
  ],
  "metaData": {
    "currentPage": 1,
    "pageSize": 50,
    "totalItems": 2,
    "totalPages": 1
  }
}
```

**Gợi ý UI:** dùng `metaData.totalItems` cho pagination; sort client-side theo `sortOrder` nếu cần (server đã sort theo `sortOrder` ASC).

---

## GET /api/gametips/{id}

Chi tiết một tip — dùng cho màn **xem/sửa** khi admin click vào một dòng.

**Request**

```http
GET /api/gametips/b0000000-0001-4001-8001-000000000001
```

**Response 200**

```json
{
  "isSuccess": true,
  "message": "Game tip retrieved successfully",
  "data": {
    "id": "b0000000-0001-4001-8001-000000000001",
    "title": "Hệ Sinh Thái",
    "content": "...",
    "sortOrder": 0,
    "isActive": true,
    "isDeleted": false
  },
  "metaData": null
}
```

**Response 404** — id không tồn tại hoặc đã soft delete

```json
{
  "status": false,
  "code": 404,
  "message": "Game tip not found.",
  "data": null
}
```

---

## POST /api/gametips

Tạo tip mới. **Chỉ Admin/SuperAdmin.**

**Request**

```http
POST /api/gametips
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "title": "Thu Hoạch",
  "content": "Thu hoạch khi cây đạt giai đoạn cuối để nhận hoa và XP. Hoa thu được sẽ vào kho đồ.",
  "sortOrder": 1,
  "isActive": true
}
```


| Field       | Type   | Bắt buộc | Validation                 |
| ----------- | ------ | -------- | -------------------------- |
| `title`     | string | Có       | Không rỗng, max 100 ký tự  |
| `content`   | string | Có       | Không rỗng, max 3000 ký tự |
| `sortOrder` | int    | Có       | `>= 0`                     |
| `isActive`  | bool   | Không    | Default `true`             |


**Response 200**

```json
{
  "isSuccess": true,
  "message": "Game tip added successfully",
  "data": {
    "id": "xxxxxxxx-xxxx-xxxx-xxxx-xxxxxxxxxxxx",
    "title": "Thu Hoạch",
    "content": "...",
    "sortOrder": 1,
    "isActive": true,
    "isDeleted": false
  },
  "metaData": null
}
```

`id` do server sinh — FE lưu lại để PUT/DELETE sau này.

**Response 400 — validation**

```json
{
  "status": false,
  "code": 400,
  "message": "Content is required.",
  "data": null
}
```

---

## PUT /api/gametips/{id}

Cập nhật tip. **Partial update** — chỉ field gửi lên mới đổi (string rỗng `""` không ghi đè title/content).

**Request**

```http
PUT /api/gametips/b0000000-0001-4001-8001-000000000002
Authorization: Bearer <token>
Content-Type: application/json
```

```json
{
  "title": "Thu Hoạch (cập nhật)",
  "content": "Nội dung mới...",
  "sortOrder": 2,
  "isActive": false
}
```


| Field       | Type    | Validation             |
| ----------- | ------- | ---------------------- |
| `title`     | string? | Max 100 ký tự nếu gửi  |
| `content`   | string? | Max 3000 ký tự nếu gửi |
| `sortOrder` | int?    | `>= 0` nếu gửi         |
| `isActive`  | bool?   | —                      |


**Response 200** — trả `GameTipDto` đã cập nhật, `message`: `"Game tip updated successfully"`.

**Response 404** — id không hợp lệ hoặc không tồn tại.

---

## DELETE /api/gametips/{id}

Soft delete — set `isDeleted = true`. Tip không còn trong GET public mặc định.

**Request**

```http
DELETE /api/gametips/b0000000-0001-4001-8001-000000000002
Authorization: Bearer <token>
```

**Response 200**

```json
{
  "isSuccess": true,
  "message": "Game tip deleted successfully",
  "data": true,
  "metaData": null
}
```

**Response 400** — đã xóa trước đó: `"Game tip already deleted."`

**Gợi ý UI:** sau DELETE, refresh list hoặc remove row khỏi state local.

---

## Ví dụ fetch (JavaScript / TypeScript)

```ts
const BASE_URL = 'http://20.40.58.246:5000';

export type GameTip = {
  id: string;
  title: string;
  content: string;
  sortOrder: number;
  isActive: boolean;
  isDeleted: boolean;
};

type ApiListResponse<T> = {
  isSuccess: boolean;
  message: string;
  data: T;
  metaData: { currentPage: number; pageSize: number; totalItems: number; totalPages: number } | null;
};

type ApiError = { status: false; code: number; message: string; data: null };

/** Danh sách cho admin — bao gồm inactive, không lấy đã xóa */
export async function fetchGameTipsAdmin(token: string): Promise<GameTip[]> {
  const res = await fetch(
    `${BASE_URL}/api/gametips?isDeleted=false&pageSize=100`,
    { headers: { Authorization: `Bearer ${token}` } },
  );
  const json: ApiListResponse<GameTip[]> | ApiError = await res.json();
  if (!res.ok) throw new Error('message' in json ? json.message : 'Request failed');
  return json.data.sort((a, b) => a.sortOrder - b.sortOrder);
}

/** Public — giống game client */
export async function fetchGameTipsPublic(): Promise<GameTip[]> {
  const res = await fetch(`${BASE_URL}/api/gametips`);
  const json: ApiListResponse<GameTip[]> = await res.json();
  return json.data;
}

export async function createGameTip(
  token: string,
  body: { title: string; content: string; sortOrder: number; isActive?: boolean },
): Promise<GameTip> {
  const res = await fetch(`${BASE_URL}/api/gametips`, {
    method: 'POST',
    headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
    body: JSON.stringify({ isActive: true, ...body }),
  });
  const json = await res.json();
  if (!res.ok) throw new Error(json.message);
  return json.data;
}

export async function updateGameTip(
  token: string,
  id: string,
  body: Partial<Pick<GameTip, 'title' | 'content' | 'sortOrder' | 'isActive'>>,
): Promise<GameTip> {
  const res = await fetch(`${BASE_URL}/api/gametips/${id}`, {
    method: 'PUT',
    headers: { Authorization: `Bearer ${token}`, 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  });
  const json = await res.json();
  if (!res.ok) throw new Error(json.message);
  return json.data;
}

export async function deleteGameTip(token: string, id: string): Promise<void> {
  const res = await fetch(`${BASE_URL}/api/gametips/${id}`, {
    method: 'DELETE',
    headers: { Authorization: `Bearer ${token}` },
  });
  const json = await res.json();
  if (!res.ok) throw new Error(json.message);
}
```

---

## Checklist thiết kế UI admin

- [ ] Form tạo/sửa: `title` (input), `content` (textarea có đếm ký tự 3000), `sortOrder` (number), `isActive` (switch)
- [ ] Preview tab: render mock tab bar từ `title` + preview `content` bên dưới
- [ ] List sort theo `sortOrder`; badge "Ẩn" khi `isActive === false`
- [ ] Confirm trước DELETE; sau thao tác gọi lại GET list
- [ ] Hiển thị lỗi validation từ `message` (400)
- [ ] Không hardcode `id` — luôn lấy từ GET (seed mẫu: `[docs/tips-from-db/seed-ids.md](tips-from-db/seed-ids.md)`)

---

## Liên quan game client (Godot)

- Client gọi `GET /api/gametips` (anonymous) khi login, cache local.
- Chỉ tip `isActive=true` và chưa xóa được trả về với query mặc định.
- Thay đổi admin có hiệu lực sau khi player **đăng nhập lại** hoặc client refresh tips.

---

## Swagger

Chạy API ở Development → `/swagger` → nhóm **GameTips** để thử request trực tiếp.