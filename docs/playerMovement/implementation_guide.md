# Chi tiết Triển khai: Dynamic Hold Joystick & Player Movement

Tài liệu này tường thuật lại quá trình triển khai hệ thống điều khiển nhân vật và Joystick động cho dự án mobile **Flow & Flora**.

## 1. Mục tiêu
Tạo ra trải nghiệm điều khiển cao cấp, chơi bằng một tay cho game màn hình dọc (portrait), tương tự như *Cats & Soup*, tập trung vào:
- **Giao diện sạch (Clean UI)**: Joystick mặc định được ẩn đi.
- **Tương tác có chủ đích**: Joystick chỉ hiện ra sau khi nhấn giữ 0.5 giây để tránh việc di chuyển nhầm khi người dùng đang muốn tương tác với khu vườn.
- **Di chuyển mượt mà**: Có độ gia tốc và giảm tốc để tạo cảm giác nhân vật có trọng lượng.

---

## 2. Triển khai Kỹ thuật

### A. Joystick Nhấn giữ Động (`HoldJoystick.cs`)
Hệ thống điều khiển được xây dựng dựa trên **New Input System** của Unity và `OnScreenControl` để đảm bảo tương thích tốt nhất với các thiết bị hiện đại.

#### Các tính năng chính:
- **Phát hiện Nhấn giữ (Long Press)**: Thay vì dùng vòng lặp `Update()` tốn tài nguyên, chúng tôi sử dụng **Coroutine** (`HoldCountdownRoutine`). Nó sẽ bắt đầu khi `OnPointerDown` và tự hủy khi `OnPointerUp` nếu chưa đủ thời gian yêu cầu.
- **Định vị Động**: Khi kích hoạt, Joystick được đặt chính xác tại vị trí chạm của người dùng thông qua `RectTransformUtility.ScreenPointToWorldPointInRectangle`.
- **Tối ưu Hiệu năng**: 
    - `Canvas` và `UI Camera` được lưu tạm (cache) trong hàm `Awake()` để tránh việc gọi `GetComponent` liên tục trong các sự kiện `OnDrag` tần suất cao.
    - Điểm tâm (Pivot) được thiết lập chính xác là `(0.5, 0.5)` cho cả Background và Handle để đảm bảo ngón tay nằm đúng trung tâm Joystick.

### B. Logic Di chuyển Nhân vật (`PlayerMovement.cs`)
Script di chuyển được tối ưu để loại bỏ cảm giác "robot" khi thay đổi tốc độ tức thời.

#### Các tính năng chính:
- **Làm mượt (Acceleration/Deceleration)**: Sử dụng `Vector2.MoveTowards` với tỉ lệ gia tốc xác định để tạo cảm giác mượt mà khi bắt đầu và dừng lại.
- **Phản hồi Thị giác**: Tự động lật mặt nhân vật (Flip Sprite) dựa trên hướng di chuyển ngang (`_spriteRenderer.flipX`).
- **Đồng bộ Animation**: Cập nhật các tham số Animator (`Horizontal`, `Vertical`, `Speed`, và `LastDirection`) để điều khiển các Blend Tree 4 hướng hoặc 8 hướng.

---

## 3. Tuân thủ Tiêu chuẩn Senior
Quá trình triển khai tuân thủ nghiêm ngặt các quy tắc trong **Senior Developer Guidelines**:
- **Phân tách trách nhiệm (Separation of Concerns)**: Logic nhập liệu UI (`HoldJoystick`) tách biệt hoàn toàn với logic vật lý di chuyển (`PlayerMovement`).
- **Quản lý bộ nhớ**: Không phát sinh rác (Garbage Collection) trong vòng lặp di chuyển bằng cách tránh dùng LINQ và các cấp phát tạm thời.
- **Không dùng Script đơn khối (Monolithic)**: Mỗi script chỉ giữ một trách nhiệm duy nhất và rõ ràng.
- **Tài liệu hóa**: Mọi logic code đều được chú thích bằng tiếng Anh để dễ dàng bảo trì toàn cầu.

---

## 4. Hướng dẫn thiết lập cho Developer
1. **Camera**: Chỉnh `Main Camera` Orthographic Size về khoảng `5-7` để có tầm nhìn nhân vật tốt nhất.
2. **UI Touch Area**: Tạo một UI Image trong suốt (Alpha = 0) phủ kín màn hình để làm vùng nhận diện tương tác.
3. **Joystick RectTransform**: 
    - Chỉnh **Pivot** thành `(0.5, 0.5)`.
    - Chỉnh **Anchors** thành `Center/Middle`.
4. **Kết nối**: Gắn script `HoldJoystick` vào Touch Area và kéo các tham chiếu `Joystick_Background` và `Handle` vào Inspector.

---
*Biên soạn bởi Trợ lý AI Antigravity*
