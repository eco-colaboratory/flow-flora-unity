# Hướng dẫn Triển khai: Optimistic UI cho Hệ thống Trồng Cây (Client-Side Prediction)

## 1. Tổng quan (Overview)
Tính năng **Optimistic UI (Client-Side Prediction)** được áp dụng cho quá trình trồng cây nhằm loại bỏ độ trễ mạng (network latency), mang lại trải nghiệm người dùng với tốc độ phản hồi 0ms. Khi người chơi thao tác trồng cây, hệ thống Local sẽ "dự đoán" thành công, cập nhật ngay lập tức giao diện vườn và túi đồ, sau đó âm thầm đồng bộ với Server (Background Sync).

## 2. Quyết định Kiến trúc (Architectural Decisions)
- **Local Prediction:** `PlotController` gọi `GardenManager.OptimisticPlant()`. Giao diện cập nhật ngay lập tức mà không đợi phản hồi từ Server.
- **State Lock (Pending Sync):** Thêm cờ `IsPendingSync` vào `PlotState` để ngăn chặn các tương tác chồng chéo lên cùng một ô đất khi nó đang chờ đồng bộ lên Server.
- **Background Sync:** Sử dụng `CareAction` (bổ sung trường `ActionId` và `ItemId`) để đóng gói payload và gửi lên Server một cách bất đồng bộ thông qua `SyncBatchActionsUseCase`.
- **Rollback Mechanism:** Nếu đồng bộ thất bại (ví dụ: mất kết nối, server từ chối), `GardenManager` sẽ tự động hoàn tác (rollback) trạng thái Local: xóa cây trên ô đất và cộng lại hạt giống vào túi đồ thông qua `InventoryManager`.

## 3. Cấu trúc Lớp (Class Structures)

### Domain Layer
- **`PlotState.cs`**: Bổ sung `public bool IsPendingSync`.
- **`CareAction.cs`**: Bổ sung `public string ActionId` (cho Idempotency) và `public string ItemId` (chứa Seed ID).

### Application Layer
- **`GardenManager.cs`**: Thêm phương thức `OptimisticPlant(string plotId, string seedId)` chịu trách nhiệm orchestrate 3 bước (Predict, Sync, Rollback).
- **`InventoryManager.cs`**: Thêm phương thức đồng bộ `LocalRemoveItem()` và `LocalAddItem()` để phục vụ Prediction và Rollback mà không cần đợi API.
- **`PlotController.cs`**: Bắt sự kiện Click và gọi `OptimisticPlant()` thay vì `SyncActions()`.

### Infrastructure Layer
- **`MockGardenService.cs`**: Cập nhật logic xử lý mô phỏng để đọc `ItemId` trực tiếp từ `CareAction` thay vì parse chuỗi `ActionType`.

## 4. Luồng Logic (Logic Flow)
1. **User Input:** Người chơi cầm hạt giống và click vào `PlotView`.
2. **Local Predict:** 
   - `PlotController` kiểm tra điều kiện (có hạt giống, đất trống).
   - Gọi `GardenManager.OptimisticPlant()`.
   - `PlotState.IsPendingSync` = true.
   - `PlotState.Plant(seedId)` được gọi.
   - `InventoryManager.LocalRemoveItem()` được gọi để trừ túi đồ.
   - Event `OnGardenStateUpdated` được phát (UI vẽ cây ngay).
3. **Sync to Server:**
   - Tạo đối tượng `CareAction` với `ActionType = "PLANT"` và `ItemId = seedId`.
   - `GardenManager` gọi `SyncBatchActionsUseCase`.
4. **Reconciliation (Phán xử):**
   - **Nếu Server trả về thành công:** Set `PlotState.IsPendingSync` = false. Cập nhật lại state chuẩn từ server.
   - **Nếu Server trả về thất bại (Catch Exception):** Gọi `PlotState.Clear()`, `InventoryManager.LocalAddItem()` để trả lại hạt giống. Phát lại event cập nhật UI để xóa cây lỗi.
