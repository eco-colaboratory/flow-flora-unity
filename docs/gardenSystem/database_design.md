# Thiết kế Cơ sở dữ liệu: Hệ thống Khu vườn & Trồng cây

Tài liệu này mô tả cấu trúc các bảng database cần thiết để quản lý dữ liệu khu vườn và đồng bộ giữa Unity Game và Web Admin.

## 1. Sơ đồ Thực thể (Entity Relationship)
- Một **User** có thể có một hoặc nhiều **Garden**.
- Một **Garden** có nhiều **Plot** (ô đất).
- Một **Plot** có thể trống hoặc chứa một **Plant** (thông qua `PlantDefinition`).
- Một **User** có một **Inventory** chứa nhiều **Item**.

## 2. Chi tiết các Bảng (Tables)

### A. Bảng `PlantDefinitions` (Dữ liệu tĩnh về loài cây)
Lưu trữ thông tin cấu hình các loài hoa trong game.
| Trường | Kiểu dữ liệu | Mô tả |
| :--- | :--- | :--- |
| `id` | UUID/Int (PK) | ID duy nhất của loài hoa. |
| `name` | String | Tên loài hoa (Hướng dương, Hồng, ...). |
| `base_growth_time` | Int | Tổng thời gian trưởng thành dự kiến (giây). |
| `watering_xp` | Int | XP nhận được mỗi lần tưới nước. |
| `fertilizing_xp` | Int | XP nhận được mỗi lần bón phân. |
| `watering_cooldown` | Int | Thời gian hồi chiêu tưới nước (giây). |
| `stages_config` | JSON | Mảng các ngưỡng XP để lên cấp (Level 1-7). |

### B. Bảng `UserGardens` (Quản lý khu vườn của người chơi)
| Trường | Kiểu dữ liệu | Mô tả |
| :--- | :--- | :--- |
| `id` | UUID (PK) | ID khu vườn. |
| `user_id` | UUID (FK) | ID chủ sở hữu. |
| `garden_name` | String | Tên khu vườn (nếu có). |
| `created_at` | DateTime | Ngày tạo. |

### C. Bảng `Plots` (Chi tiết từng ô đất)
Đây là bảng quan trọng nhất để đồng bộ trạng thái cây trồng.
| Trường | Kiểu dữ liệu | Mô tả |
| :--- | :--- | :--- |
| `id` | UUID (PK) | ID ô đất. |
| `garden_id` | UUID (FK) | Thuộc khu vườn nào. |
| `plot_index` | Int | Vị trí ô đất trong lưới (Grid Index). |
| `plant_definition_id` | UUID (FK) | ID loài cây đang trồng (Null nếu trống). |
| `current_xp` | Int | XP hiện tại của cây. |
| `current_stage` | Int | Giai đoạn hiện tại (1-7) - Lưu cache để query nhanh. |
| `is_occupied` | Boolean | Ô đất có đang được sử dụng không. |
| `last_watered_at` | DateTime | Lần cuối tưới nước (Server dùng để validate cooldown). |
| `last_fertilized_at`| DateTime | Lần cuối bón phân (Server dùng để validate cooldown). |
| `planted_at` | DateTime | Thời điểm bắt đầu trồng. |

### D. Bảng `UserInventory` (Kho đồ người dùng)
| Trường | Kiểu dữ liệu | Mô tả |
| :--- | :--- | :--- |
| `id` | UUID (PK) | ID bản ghi. |
| `user_id` | UUID (FK) | ID người dùng. |
| `item_type` | Enum | Loại vật phẩm (SEED, FERTILIZER, MEDICINE). |
| `item_id` | UUID | ID cụ thể của vật phẩm (ví dụ ID loài hoa nếu là hạt giống). |
| `quantity` | Int | Số lượng hiện có. |

## 3. Các API Endpoints dự kiến (Server Authoritative)
- `GET /api/metadata/plants`: Lấy dữ liệu cấu hình các loài hoa (cân bằng game từ Web).
- `GET /api/garden/{userId}`: Lấy toàn bộ trạng thái khu vườn.
- `POST /api/garden/plant`: (Transaction) Trừ vật phẩm kho đồ -> Tạo cây trong Plot.
- `POST /api/garden/care/batch`: Gửi mảng các hành động vuốt (Water, Fertilize). Server validate từng hành động dựa trên DB timestamp trước khi cộng XP.
- `GET /api/inventory/{userId}`: Lấy danh sách vật phẩm.

## 4. Chiến lược Đồng bộ & Bảo mật
1. **Khởi động (Loading):** Unity gọi `/api/metadata/plants` để cập nhật các chỉ số cân bằng (cooldown, XP requirement) vào ScriptableObject runtime.
2. **Thao tác (Swipe):** Unity lưu hành động vào **Action Queue**. Khi kết thúc vuốt hoặc sau mỗi 2s, gửi mảng hành động lên `/api/garden/care/batch`.
3. **Xác thực (Validation):** Server không nhận XP từ Client. Server lấy `last_action_at` từ DB, so sánh với thời gian thực và `cooldown` trong Metadata để quyết định có cộng XP hay không.
4. **Phản hồi:** Server trả về trạng thái mới nhất của các Plot đã tương tác. Client cập nhật lại giao diện.

---
**Trạng thái:** Tài liệu thiết kế sơ bộ.
