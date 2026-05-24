# Plant EXP Display — Hướng Dẫn Config Unity Editor

> Code đã hoàn chỉnh (`PlantExpBarView.cs`, `PlantView.cs`). Tài liệu này hướng dẫn **setup prefab và wiring trong Unity Editor** để thanh EXP hiện thị đúng trên từng cây.

---

## Tổng quan luồng dữ liệu

```
GardenManager.OnGardenStateUpdated
  → GardenPresenter.HandleGardenStateUpdated
    → PlotView.Refresh(plot)
      → PlantView.UpdateVisuals(state, prefab, template)
        → PlantExpBarView.Refresh(state, template)   ← hiển thị trên màn hình
```

---

## Cấu trúc Prefab cần dựng

Mỗi loại hoa (Sunflower, Rose, ...) cần 1 prefab có cấu trúc như sau:

```
Plant_Sunflower (root)              ← PlantView component gắn ở đây
├── SpriteRoot (Sprite Renderer)    ← Sprite của cây
└── ExpBar (Canvas)                 ← PlantExpBarView component gắn ở đây
    ├── ProgressGroup (GameObject)  ← _progressGroup (ẩn khi MAX stage)
    │   ├── Background (Image)      ← nền của thanh bar
    │   │   └── Fill (Image)        ← _fillImage (Fill Type = Filled, Horizontal)
    │   └── XpLabel (TMP_Text)      ← _xpLabel (hiện "0 / 300")
    ├── LevelLabel (TMP_Text)       ← _levelLabel (hiện "Lv.1")
    └── MaxBadge (GameObject)       ← _maxBadge (hiện khi đạt max stage)
        └── MaxText (TMP_Text)      ← text "MAX"
```

---

## Các bước thực hiện

### Bước 1 — Mở hoặc tạo Plant Prefab

1. Trong **Project Window**, tìm prefab của từng loại cây (ví dụ: `Plant_Sunflower.prefab`).
2. Double-click để mở ở **Prefab Mode**.
3. Nếu chưa có prefab → tạo mới: right-click → Create Empty → đặt tên → kéo vào Project Window để biến thành prefab.

---

### Bước 2 — Gán PlantView lên root

1. Chọn **root GameObject** của prefab (ví dụ: `Plant_Sunflower`).
2. **Add Component** → tìm `PlantView`.
3. Trường `_expBar` sẽ được auto-detect qua `GetComponentInChildren` ở runtime — **không cần gán tay** nếu `PlantExpBarView` nằm trong con.

---

### Bước 3 — Tạo child Canvas cho EXP Bar

1. Right-click lên root prefab → **UI → Canvas**.
2. Đặt tên GameObject là `ExpBar`.
3. Trong component **Canvas**:
   - **Render Mode** → `World Space`
   - **Scale** → `0.01` cả 3 trục (để không quá to so với sprite)
4. Điều chỉnh **vị trí Y** (ví dụ: `Y = 1.5`) để bar nằm phía trên cây.
5. Trong **Canvas Scaler** (nếu có): xoá đi hoặc để mặc định.

---

### Bước 4 — Tạo ProgressGroup

1. Right-click vào `ExpBar` → **Create Empty** → đặt tên `ProgressGroup`.
2. Đây là container sẽ bị `SetActive(false)` khi cây đạt MAX stage.

---

### Bước 5 — Tạo Fill Bar

1. Right-click vào `ProgressGroup` → **UI → Image** → đặt tên `Background`.
   - Gán sprite nền (hình pill / rounded rect tối màu) vào field `Source Image`.
   - Kích thước: khoảng `Width = 100, Height = 10` (điều chỉnh tuỳ ý).

2. Right-click vào `Background` → **UI → Image** → đặt tên `Fill`.
   - **Image Type** → `Filled`
   - **Fill Method** → `Horizontal`
   - **Fill Origin** → `Left`
   - Gán sprite màu sáng (xanh lá / vàng) vào `Source Image`.
   - Anchor: stretch toàn bộ vùng nền (Alt+Shift+click vào anchor preset → stretch both).

---

### Bước 6 — Tạo Labels

1. Right-click vào `ProgressGroup` → **UI → Text - TextMeshPro** → đặt tên `XpLabel`.
   - **Text** mặc định: `0 / 100`
   - **Font Size**: 4–6 (world-space canvas)
   - Đặt vị trí bên dưới hoặc bên phải thanh bar.

2. Right-click vào `ExpBar` (**không** phải ProgressGroup) → **UI → Text - TextMeshPro** → đặt tên `LevelLabel`.
   - **Text** mặc định: `Lv.1`
   - **Font Size**: 5–7 (nên to hơn XpLabel một chút)
   - Đặt vị trí góc trên trái hoặc trên thanh bar.

---

### Bước 7 — Tạo MaxBadge

1. Right-click vào `ExpBar` → **Create Empty** → đặt tên `MaxBadge`.
2. Bên trong `MaxBadge`:
   - Thêm **Image** (optional, sprite ngôi sao / "MAX" background).
   - Thêm **Text - TextMeshPro** với text `MAX`.
3. **Tắt MaxBadge** mặc định: trong Inspector, bỏ tick checkbox ở đầu tên GameObject (SetActive = false).

---

### Bước 8 — Gán PlantExpBarView

1. Chọn GameObject `ExpBar`.
2. **Add Component** → tìm `PlantExpBarView`.
3. Kéo và thả các references vào đúng trường:

| Trường | Kéo từ |
|---|---|
| `_fillImage` | `Fill` (Image trong Background) |
| `_levelLabel` | `LevelLabel` (TMP_Text) |
| `_xpLabel` | `XpLabel` (TMP_Text) |
| `_maxBadge` | `MaxBadge` (GameObject) |
| `_progressGroup` | `ProgressGroup` (GameObject) |

---

### Bước 9 — Gán Plant Prefab vào ItemDataSO

1. Trong Project Window, tìm **ItemDataSO** của hạt giống tương ứng (ví dụ: `flower_sunflower`).
2. Chọn asset → Inspector → trường **Plant Prefab** → kéo prefab vừa setup vào.
3. Lặp lại cho tất cả các loại hoa.

---

### Bước 10 — Lưu Prefab

1. Trong Prefab Mode: **Ctrl+S** để lưu.
2. Thoát Prefab Mode (nhấn `<` hoặc nút Back trên breadcrumb).
3. Lặp lại Bước 1–10 cho từng loại hoa.

---

## Smoke Test

### Test 1 — Bar hiển thị khi trồng cây

1. Enter Play Mode.
2. Trồng một cây (Sunflower hoặc Rose).
3. Kỳ vọng:
   - Cây xuất hiện trên plot.
   - Phía trên cây thấy thanh EXP với `Lv.1` và `0 / 100`.
   - Bar trống (fill = 0).

### Test 2 — Bar cập nhật khi tưới / bón

1. Dùng Watering Can lên cây vừa trồng (mock cấp +20 XP).
2. Kỳ vọng: `_fillImage.fillAmount` tăng, label `XpLabel` đổi thành `20 / 100`.

### Test 3 — MAX badge hiện khi đủ XP

1. Bón đủ để XP ≥ 300 (max stage cho mock data).
2. Kỳ vọng:
   - `ProgressGroup` ẩn đi.
   - `MaxBadge` hiện ra với text `MAX`.
   - `LevelLabel` hiển thị `Lv.7`.

---

## Lỗi thường gặp

| Triệu chứng | Nguyên nhân | Cách sửa |
|---|---|---|
| Bar không thấy trong Play Mode | `PlantPrefab` chưa gán trong ItemDataSO | Bước 9 |
| Bar thấy nhưng không update | `PlantExpBarView` không tìm được `PlantView` | Đảm bảo cả 2 nằm trong cùng prefab hierarchy |
| Text hiện `TMP` thay vì số | TextMeshPro package chưa import | Window → Package Manager → tìm TextMeshPro → Install |
| Bar bị sprite cây che mất | Sorting order thấp hơn sprite | Canvas → `Sorting Layer` đặt thành `UI` hoặc tăng `Order in Layer` |
| `_fillImage` fill không hoạt động | Image Type chưa set thành `Filled` | Chọn `Fill` Image → Inspector → Image Type = Filled |
