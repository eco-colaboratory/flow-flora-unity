# Database Schema Design

## 1. User
Lưu thông tin đăng nhập, hồ sơ người chơi và phân quyền truy cập hệ thống.

| Trường         | Kiểu dữ liệu                          | Ghi chú                               |
|----------------|--------------------------------------|---------------------------------------|
| id             | GUID (PK)                            | Khóa chính                            |
| email          | String                               | Email                                 |
| username       | String                               | Tên đăng nhập                         |
| password_hash  | String                               | Mật khẩu đã mã hóa                    |
| first_name     | String                               | Họ                                    |
| last_name      | String                               | Tên                                   |
| role           | Enum (PLAYER, ADMIN, SUPER_ADMIN)    | Phân quyền                            |
| currency       | Int                                  | Tiền trong game                       |
| level          | Int                                  | Level người chơi                      |
| isBanned       | Boolean                              | Người dùng bị ban hay không           |

---

## 2. FlowerTemplate (Hoa mẫu)
Định nghĩa các chủng loại hoa, giá cơ bản và hiệu ứng synergy.

| Trường       | Kiểu dữ liệu    | Ghi chú                       |
|--------------|-----------------|-------------------------------|
| id           | GUID (PK)       | Khóa chính                    |
| name         | String          | Tên của hoa                   |
| base_price   | Int             | Giá cơ bản                    |
| image_url    | String          | Ảnh đại diện                  |
| synergy_id   | GUID (FK)       | FK tới bảng Synergy           |

---

## 3. PlantedFlower (Cây đang sống của user)
Lưu thông tin cây hoa đang được trồng, thuộc user nào.

| Trường             | Kiểu dữ liệu   | Ghi chú                                              |
|--------------------|----------------|------------------------------------------------------|
| id                 | GUID (PK)      | Khóa chính                                           |
| flower_template_id | GUID (FK)      | FK đến FlowerTemplate                                |
| user_id            | GUID           | Chủ nhân cây                                         |
| current_xp         | Int            | XP hiện tại                                          |
| last_watered_at    | DateTime       | Lần tưới nước cuối                                   |
| last_fertilized_at | DateTime       | Lần bón phân cuối                                    |
| planted_at         | DateTime       | Thời điểm trồng                                      |

---

## 4. Item (Nước tưới, phân bón, thuốc trừ sâu)
Các vật phẩm sử dụng cho việc trồng/trị/cải thiện cây.

| Trường        | Kiểu dữ liệu                         | Ghi chú                                      |
|---------------|--------------------------------------|----------------------------------------------|
| id            | GUID (PK)                            | Khóa chính                                   |
| name          | String                               | Tên vật phẩm                                 |
| price         | Int                                  | Giá vật phẩm                                 |
| image_url     | String                               | Ảnh minh họa                                 |
| cooldown_time | Int                                  | Thời gian hồi (giây hoặc phút, tùy hệ thống) |
| type          | Enum (WATER, FERTILIZER, PESTICIDE)  | Phân loại                                    |
| received_exp  | Int                                  | EXP nhận khi dùng vật phẩm                   |

---

## 5. Decor (Đồ trang trí)
Vật phẩm trang trí khu vườn/cây của người chơi.

| Trường    | Kiểu dữ liệu    | Ghi chú    |
|-----------|-----------------|------------|
| id        | GUID (PK)       | Khóa chính |
| name      | String          |            |
| price     | Int             |            |
| image_url | String          |            |

---

## 6. Synergy (Hiệu ứng tương sinh)
Quản lý các buff khi kết hợp/đặt các loại hoa gần nhau.

| Trường         | Kiểu dữ liệu    | Ghi chú                            |
|----------------|-----------------|------------------------------------|
| id             | GUID (PK)       | Khóa chính                         |
| name           | String          | Tên hiệu ứng tương sinh            |
| xp_plus        | Int             | Thêm XP khi có synergy             |
| cooldown_minus | Int             | Giảm cooldown khi có synergy       |

---

## 7. UserGarden (Khu vườn người chơi)
Quản lý các khu vườn của mỗi user (1 user có thể nhiều garden).

| Trường      | Kiểu dữ liệu    | Ghi chú          |
|-------------|-----------------|------------------|
| id          | GUID (PK)       | Khóa chính       |
| user_id     | GUID (FK)       | FK đến User      |
| garden_name | String          | Tên khu vườn     |

---

## 8. UserInventory (Kho đồ người dùng)
Mỗi user chỉ có một kho.

| Trường        | Kiểu dữ liệu            | Ghi chú                                 |
|---------------|------------------------|-----------------------------------------|
| id            | GUID (PK)              | Khóa chính                              |
| user_id       | GUID (FK, Unique)      | FK đến User, mỗi user chỉ một inventory |
| current_slots | Int                    | Số slot hiện tại                        |

---

## 9. InventoryItem (Chi tiết vật phẩm trong Kho đồ)
Mô tả chi tiết vật phẩm của mỗi người dùng trong kho đồ.

| Trường             | Kiểu dữ liệu           | Ghi chú                                  |
|--------------------|------------------------|------------------------------------------|
| id                 | GUID (PK)              | Khóa chính                               |
| inventory_id       | GUID (FK)              | FK đến UserInventory                     |
| flower_template_id | GUID (FK, nullable)    | FK đến FlowerTemplate nếu là hạt giống   |
| item_id            | GUID (FK, nullable)    | FK đến Item nếu là item dùng được        |
| decor_id           | GUID (FK, nullable)    | FK đến Decor nếu là vật trang trí         |
| quantity           | Int                    | Số lượng hiện có của vật phẩm này        |

---

## 10. Plot (Chi tiết từng ô đất)
Quản lý từng ô đất trong garden, mối liên hệ với cây đang sống.

| Trường             | Kiểu dữ liệu        | Ghi chú                                         |
|--------------------|---------------------|-------------------------------------------------|
| id                 | GUID (PK)           | Khóa chính                                      |
| garden_id          | GUID (FK)           | FK đến UserGarden                               |
| plot_index         | Int                 | Vị trí ô đất trong lưới (0-8)                   |
| planted_flower_id  | GUID (FK, nullable) | Trỏ về PlantedFlower, null nếu ô trống          |

---

## 11. FocusSession (Chế độ tập trung)
Quản lý lịch sử làm việc/học tập tập trung của user.

| Trường          | Kiểu dữ liệu                                 | Ghi chú                       |
|-----------------|----------------------------------------------|-------------------------------|
| id              | GUID (PK)                                    | Khóa chính                    |
| user_id         | GUID (FK)                                    | FK đến User                   |
| start_time      | DateTime                                     | Thời điểm bắt đầu             |
| target duration | Int                                          | Mục tiêu thời gian (phút)     |
| strikes         | Int                                          | Số lần vi phạm                |
| status          | Enum (IN_PROGRESS, COMPLETED, FAILED)        | Trạng thái phiên              |

---

## 12. RefreshToken
Quản lý token làm mới xác thực cho user.

| Trường       | Kiểu dữ liệu    | Ghi chú      |
|--------------|-----------------|--------------|
| id           | GUID (PK)       | Khóa chính   |
| user_id      | GUID (FK)       | FK đến User  |
| hashed_token | String          | Token đã hash|
| expires_at   | DateTime        | Hạn sử dụng  |

---

## 13. API (Tích hợp API bên ngoài)
Cấu hình các API tích hợp vào hệ thống.

| Trường            | Kiểu dữ liệu    | Ghi chú                              |
|-------------------|-----------------|--------------------------------------|
| id                | GUID (PK)       | Khóa chính                           |
| name              | String          | VD: OpenWeatherMap, WeatherAPI       |
| base_url          | String          | Đường dẫn gốc                        |
| api_key           | String          | Khóa xác thực                        |
| refresh_interval  | Int             | Tần suất gọi API (phút)              |
| last_synced_at    | DateTime        | Lần gọi API thành công gần nhất      |

---

## Ghi chú thiết kế

- Các trường có dạng *_id nullable trong InventoryItem cho phép linh hoạt lưu hạt giống, vật phẩm dùng được, trang trí.
- Tạo các ràng buộc FK, unique thích hợp cho các bảng quản lý tài sản user.

