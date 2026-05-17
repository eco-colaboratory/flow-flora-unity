# Implementation Guide: Player Bag (Inventory) System

## 1. Tổng quan (Overview)
Hệ thống này quản lý các vật phẩm của người chơi (hạt giống, phân bón, đồ trang trí, v.v.). Hệ thống tuân thủ **Clean Architecture** (4 lớp) để đảm bảo tính mở rộng, bảo mật và dễ bảo trì.
This system manages player items (seeds, fertilizers, decor, etc.). It follows **Clean Architecture** (4 layers) to ensure scalability, security, and maintainability.

## 2. Quyết định kiến trúc (Architectural Decisions)
- **Clean Architecture:** Chia thành các lớp Domain, Application, Infrastructure, và Presentation.
- **Data-Driven:** Sử dụng `ScriptableObject` để cấu hình dữ liệu vật phẩm.
- **Event-Driven:** Sử dụng C# Actions để thông báo thay đổi trạng thái (ví dụ: khi dùng hết item).
- **UI Toolkit:** Sử dụng UI Toolkit cho giao diện Túi đồ để đạt hiệu năng tốt nhất trên mobile.

## 3. Cấu trúc lớp (Class Structure)

### A. Domain Layer (`Inventory/Domain/`)
*Logic và thực thể thuần C#, không phụ thuộc vào Unity.*
- **`ItemDefinition`**: Định nghĩa dữ liệu gốc của vật phẩm (Tên, Mô tả, Loại, Icon).
- **`InventoryItem`**: Đại diện cho vật phẩm trong túi của người chơi (ItemId, Số lượng).
- **`IInventoryService`**: Interface cho các thao tác dữ liệu (Lấy danh sách, Sử dụng item).

### B. Application Layer (`Inventory/Application/`)
*Điều phối logic giữa Domain và Infrastructure.*
- **`InventoryManager`**: Quản lý trạng thái túi đồ cục bộ và phát sự kiện.
- **`UseItemUseCase`**: Xử lý logic khi người dùng chọn "Sử dụng" một vật phẩm.

### C. Infrastructure Layer (`Inventory/Infrastructure/`)
*Cài đặt kỹ thuật cho các interface ở Domain.*
- **`MockInventoryService`**: Giả lập dữ liệu từ server để phát triển.
- **`ItemDataSO`**: Wrapper ScriptableObject để cấu hình item trong Unity Inspector.

### D. Presentation Layer (`Inventory/Presentation/`)
*Các thành phần Unity và UI.*
- **`InventoryView`**: Điều khiển giao diện UI Toolkit (UXML/USS).
- **`InventoryPresenter`**: Cầu nối giữa `InventoryManager` và `InventoryView`.

## 4. Luồng xử lý (Logic Flow)
1. **Khởi tạo:** `InventoryManager` tải dữ liệu từ `IInventoryService` khi vào game.
2. **Hiển thị:** Khi mở Bag, `InventoryPresenter` yêu cầu `InventoryView` vẽ danh sách item.
3. **Sử dụng:**
   - Người chơi chọn item -> Bấm "Dùng".
   - `UseItemUseCase` kiểm tra số lượng và thực hiện hiệu ứng (ví dụ: gieo hạt).
   - Gọi API để cập nhật -> Cập nhật local state -> Refresh UI.

## 5. Lộ trình thực hiện (Implementation Roadmap)
1. **Phase 1: Domain & Data Structure** - Tạo các Entity và ScriptableObject.
2. **Phase 2: Infrastructure** - Cài đặt Mock Service để có dữ liệu test.
3. **Phase 3: Application Logic** - Viết `InventoryManager` và `UseItemUseCase`.
4. **Phase 4: UI Development** - Thiết kế UXML/USS và viết `InventoryView`.
5. **Phase 5: Integration** - Kết nối Túi đồ với hệ thống Vườn (Garden) để có thể gieo hạt từ túi đồ.

---
**Status:** Planning.
**Language Rule:** All code comments and logs must be in English.
