# Harvest System — Hướng Dẫn Config Unity Editor

> Code đã hoàn chỉnh. Tài liệu này hướng dẫn các bước **phải làm trong Unity Editor** để hệ thống thu hoạch chạy được.

---

## Tổng quan những việc cần làm

| # | Việc cần làm | Bắt buộc? |
|---|---|---|
| 1 | Tạo 2 ItemDataSO cho harvest product | ✅ Bắt buộc |
| 2 | Thêm 2 asset vào MainCatalog | ✅ Bắt buộc |
| 3 | Thêm Harvest Button vào HUD toolbar | ✅ Bắt buộc |
| 4 | Kiểm tra InteractionManager có đủ references | ✅ Bắt buộc |
| 5 | Smoke test trong Play Mode | ✅ Kiểm tra cuối |

---

## 1. Tạo ItemDataSO cho Harvest Products

Mỗi loại hoa cần 1 asset riêng. Lặp lại bước này 2 lần.

### Bước thực hiện

1. Trong **Project Window**, điều hướng đến thư mục chứa các ItemDataSO hiện có (ví dụ: `Assets/_Project/Data/Items/`).
2. Right-click → **Create → EcoGame → Inventory → Item Data**.
3. Đặt tên file đúng theo bảng dưới.
4. Chọn asset vừa tạo → điền các trường trong Inspector:

### Asset 1 — Hoa Hướng Dương

| Field | Giá trị |
|---|---|
| **File name** | `harvest_sunflower_bloom` |
| **Category** | `HarvestProduct` |
| **Id** | `harvest_sunflower_bloom` |
| **Display Name** | Hoa Hướng Dương |
| **Description** | Bông hoa hướng dương thu hoạch từ cây trưởng thành. |
| **Price** | 50 (hoặc tuỳ thiết kế) |
| **Icon** | Kéo sprite hoa hướng dương vào đây |
| Các trường Seed / Consumable | **Để trống** (không phải seed/consumable) |

### Asset 2 — Hoa Hồng

| Field | Giá trị |
|---|---|
| **File name** | `harvest_rose_bloom` |
| **Category** | `HarvestProduct` |
| **Id** | `harvest_rose_bloom` |
| **Display Name** | Hoa Hồng |
| **Description** | Bông hoa hồng thu hoạch từ cây trưởng thành. |
| **Price** | 80 (hoặc tuỳ thiết kế) |
| **Icon** | Kéo sprite hoa hồng vào đây |
| Các trường Seed / Consumable | **Để trống** |

> **Lưu ý:** Trường `Id` phải khớp chính xác chuỗi `harvest_sunflower_bloom` / `harvest_rose_bloom` — đây là key mà code dùng để tra cứu.

---

## 2. Thêm 2 Asset vào MainCatalog

1. Trong Project Window, tìm và chọn `MainCatalog` (asset kiểu `ItemCatalogSO`).
2. Trong Inspector, tìm mảng **All Items**.
3. Tăng `Size` lên 2 slot, sau đó kéo 2 asset vừa tạo (`harvest_sunflower_bloom`, `harvest_rose_bloom`) vào 2 slot mới.
4. Nhấn **Ctrl+S** để lưu.

---

## 3. Thêm Harvest Button vào HUD Toolbar

### Tạo button trong Scene

1. Trong **Hierarchy**, tìm GameObject chứa HUD toolbar (thường là con của Canvas gốc).
2. Right-click vào toolbar → **UI → Button - TextMeshPro**.
3. Đặt tên GameObject là `HarvestButton`.
4. Thiết lập giao diện button (icon lưỡi hái / kéo cắt, v.v.) trong Image component.

### Gán script

1. Chọn `HarvestButton` trong Hierarchy.
2. Trong Inspector → **Add Component** → tìm `HarvestToolButton`.
3. Script không cần thêm references — nó tự gọi `InteractionManager.Instance.SelectHarvestMode()`.

> Script nằm tại: `Assets/_Project/Scripts/Modules/Garden/Presentation/Views/HarvestToolButton.cs`

---

## 4. Kiểm tra InteractionManager

1. Trong Hierarchy, tìm và chọn GameObject có component `InteractionManager`.
2. Kiểm tra 2 trường bắt buộc trong Inspector:

| Trường | Cần gán gì |
|---|---|
| **Active Tool Icon** | Image component trên HUD hiển thị icon tool đang chọn |
| **Default Icon** | Sprite mặc định khi không có tool nào được chọn |

> Nếu `Default Icon` chưa có → khi vào Harvest Mode icon sẽ không đổi nhưng gameplay vẫn hoạt động. Không crash.

---

## 5. Smoke Test trong Play Mode

Thực hiện theo thứ tự để xác nhận toàn bộ luồng hoạt động:

### Test 1 — Thu hoạch thành công

1. Enter Play Mode.
2. Chờ `_mockPlots[0]` (plot đầu tiên) hiển thị cây hướng dương (đã pre-plant ở `CurrentXp = 50`).
3. Tưới / bón đủ để cây đạt **stage 7** (XP ≥ 300 — xem MockGardenService).
4. Click **Harvest Button** → icon trên HUD đổi về default.
5. Click vào plot đó → plot trở thành đất trống.
6. Mở Bag UI → tab **All** → thấy `Hoa Hướng Dương` với số lượng 1.
7. Chọn item đó → nút **Use** bị disable (đúng hành vi).

### Test 2 — Thu hoạch khi cây chưa đủ stage

1. Trồng một cây mới (chưa tưới lần nào → stage 1).
2. Vào Harvest Mode → click vào plot đó.
3. Kỳ vọng: **không có gì xảy ra**, Console in cảnh báo "Not ready to harvest".
4. Plot vẫn có cây, inventory không thay đổi.

### Test 3 — Trồng lại sau khi thu hoạch

1. Sau khi thu hoạch (plot trống), đổi sang Planting Mode.
2. Chọn một hạt giống từ Bag → click vào plot vừa thu hoạch.
3. Kỳ vọng: cây mới xuất hiện, hạt giống bị trừ khỏi inventory.

---

## Lỗi thường gặp

| Triệu chứng | Nguyên nhân | Cách sửa |
|---|---|---|
| Console: `Reference ID 'harvest_sunflower_bloom' not found in catalog` | Chưa thêm asset vào MainCatalog | Làm lại Bước 2 |
| Item xuất hiện trong inventory nhưng icon trống | `Icon` chưa gán trong ItemDataSO | Gán sprite vào field Icon của asset |
| Nhấn Harvest Button không có phản hồi | `InteractionManager` không có trong Scene | Kiểm tra Hierarchy, đảm bảo có GameObject với component InteractionManager |
| Plot không bị xóa sau khi click | `GardenManager.Instance` null hoặc cây chưa đủ stage | Xem Console để đọc cảnh báo cụ thể |
