# Unity Editor Setup Guide — DB Schema Alignment

**Date:** 2026-05-24
**Audience:** Developer reconfiguring the Editor after the codebase migration to the new backend schema.
**Đối tượng:** Developer cấu hình lại Unity Editor sau khi codebase đã đổi sang schema mới của BE.

---

## 0. Why this guide exists / Tại sao cần guide này

The C# Domain layer was rewritten in place to match the new DB schema. Class names that you bind to in the Inspector changed semantics:

- `PlantDefinition` → `FlowerTemplate` (deleted client SO `PlantDataSO`, new `FlowerTemplateSO`)
- `PlotState` → `Plot`
- `PlantState` → `PlantedFlower`
- `ItemDefinition` → split into `Item` (consumables) + `Decor` + `FlowerTemplate` (seeds)
- `InventoryItem` is now **polymorphic** with three nullable FK slots (`FlowerTemplateId`, `ItemId`, `DecorId`) discriminated by `Category`
- `ItemDataSO` class name preserved (so `.asset` GUIDs still resolve), but its serialized fields changed completely — all existing assets must be re-saved by Unity

Một số chức năng đã "không hoạt động" sau migration vì:
1. Serialized field names trong `ItemDataSO` đã đổi — Unity sẽ load với giá trị mặc định cho đến khi bạn mở Inspector và save lại.
2. `MainCatalog` chỉ chứa 2 seed entries — chưa có water/fertilizer SO nên `GetItemData("item_water")` trả null, dẫn đến icon thiếu và một số validate fail.
3. `MockInventoryService` seed `item_water`/`item_fertilizer` vào inventory nhưng catalog chưa biết về chúng.

---

## 1. Refresh Unity / Refresh Unity

After the code + asset changes, Unity must recompile and re-import everything:

1. Switch focus to Unity Editor → it will auto-detect changed files and recompile.
2. Watch the **Console** for compile errors. There should be **zero**. If you see errors, paste them here and ping me.
3. **Right-click** in Project window → `Reimport All` *(only if you see odd asset behaviour)*.

---

## 2. Verify the rewritten Seed assets / Kiểm tra 2 file seed đã rewrite

Tôi đã rewrite trực tiếp 2 file YAML:

- `Assets/_Project/Scripts/Data/Seed_Green_Data.asset`
- `Assets/_Project/Scripts/Data/Seed_Blue_Data.asset`

Mở từng asset trong Inspector và **xác nhận**:

### Seed_Green_Data (Sunflower)

| Field            | Value                                      |
|------------------|--------------------------------------------|
| Category         | `Seed`                                     |
| Id               | `flower_sunflower`                         |
| Display Name     | `Hạt giống Hoa Hướng Dương`                |
| Description      | `Hạt giống hoa hướng dương. Đặt lên ô đất để trồng.` |
| Price            | `50`                                       |
| Max Stack Size   | `99`                                       |
| Icon             | (sprite cũ — green icon)                   |
| Plant Prefab     | (prefab cũ — green plant)                  |
| Synergy Id       | *(empty)*                                  |
| Received Exp     | `0`                                        |
| Cooldown Time    | `0`                                        |
| Consumable Type  | `Water` (ignored — không dùng cho seed)    |

### Seed_Blue_Data (Rose)

| Field            | Value                                      |
|------------------|--------------------------------------------|
| Category         | `Seed`                                     |
| Id               | `flower_rose`                              |
| Display Name     | `Hạt giống Hoa Hồng`                       |
| Description      | `Hạt giống hoa hồng. Đặt lên ô đất để trồng.` |
| Price            | `80`                                       |
| Max Stack Size   | `99`                                       |
| Icon             | (sprite cũ — blue icon)                    |
| Plant Prefab     | (prefab cũ — blue plant)                   |
| Synergy Id       | *(empty)*                                  |
| Received Exp     | `0`                                        |
| Cooldown Time    | `0`                                        |
| Consumable Type  | `Water` (ignored)                          |

> **Quan trọng:** `Id` phải khớp **chính xác** với `FlowerTemplate.Id` trong `MockGardenService`. Đó là `flower_sunflower` và `flower_rose` (định nghĩa trong file `MockGardenService.cs`, dòng 32–53). Nếu sai → planting sẽ báo `PLANT failed — FlowerTemplate '...' not in mock catalog`.

Sau khi verify, **right-click → Save** trên mỗi asset để Unity ghi lại YAML theo format mới.

---

## 3. Create the 3 Consumable assets / Tạo 3 consumable asset

Đây là lý do "chức năng cũ không hoạt động": `MockInventoryService` cấp cho user 20 `item_water` + 5 `item_fertilizer`, nhưng catalog chưa biết về chúng nên Inventory UI hiển thị icon trắng và không có description.

Tạo 3 ScriptableObject mới — **Right-click trong `Assets/_Project/Scripts/Data/` → Create → EcoGame → Inventory → Item Data**:

### Item_Water_Data (Watering Can)

| Field            | Value                                  |
|------------------|----------------------------------------|
| Category         | `Consumable`                           |
| Id               | `item_water`                           |
| Display Name     | `Bình tưới`                            |
| Description      | `Tưới nước cho cây để tăng XP.`        |
| Price            | `20`                                   |
| Max Stack Size   | `99`                                   |
| Icon             | (gán 1 sprite icon nước)               |
| Plant Prefab     | *(để trống — chỉ dùng cho Seed)*       |
| Synergy Id       | *(empty)*                              |
| Received Exp     | `20`                                   |
| Cooldown Time    | `3600`                                 |
| Consumable Type  | `Water`                                |

### Item_Fertilizer_Data (Fertilizer)

| Field            | Value                                  |
|------------------|----------------------------------------|
| Category         | `Consumable`                           |
| Id               | `item_fertilizer`                      |
| Display Name     | `Phân bón`                             |
| Description      | `Bón cho cây để tăng XP nhanh.`        |
| Price            | `50`                                   |
| Max Stack Size   | `99`                                   |
| Icon             | (gán sprite icon phân)                 |
| Plant Prefab     | *(để trống)*                           |
| Synergy Id       | *(empty)*                              |
| Received Exp     | `50`                                   |
| Cooldown Time    | `7200`                                 |
| Consumable Type  | `Fertilizer`                           |

### Item_Pesticide_Data (Pesticide)

| Field            | Value                                  |
|------------------|----------------------------------------|
| Category         | `Consumable`                           |
| Id               | `item_pesticide`                       |
| Display Name     | `Thuốc trừ sâu`                        |
| Description      | `Bảo vệ cây khỏi sâu bệnh.`            |
| Price            | `50`                                   |
| Max Stack Size   | `99`                                   |
| Icon             | (gán sprite icon thuốc)                |
| Plant Prefab     | *(để trống)*                           |
| Synergy Id       | *(empty)*                              |
| Received Exp     | `50`                                   |
| Cooldown Time    | `7200`                                 |
| Consumable Type  | `Pesticide`                            |

> **Quan trọng:** `Id` phải khớp với `MockInventoryService.cs` (dòng 22–24) và `MockGardenService.cs` (dòng 59–67). Đó là `item_water`, `item_fertilizer`, `item_pesticide`.

---

## 4. Update MainCatalog / Cập nhật catalog tổng

Mở `Assets/_Project/Scripts/Data/MainCatalog.asset`. Trong Inspector, list **All Items** hiện có 2 entry (2 seed). Thêm 3 consumable vừa tạo:

```
All Items:
  - Seed_Green_Data       (đã có)
  - Seed_Blue_Data        (đã có)
  - Item_Water_Data       ← drag từ Project window
  - Item_Fertilizer_Data  ← drag
  - Item_Pesticide_Data   ← drag
```

Save scene/project (`Ctrl + S`).

---

## 5. Verify Manager Inspector wiring / Kiểm tra wiring của Manager

Mở scene chính (`Assets/_Project/Scenes/SampleScene.unity`).

### GardenManager GameObject

| Field             | Value                              |
|-------------------|------------------------------------|
| Use Mock Data     | ✅ (checked)                       |
| Current User Id   | `user_default`                     |

### InventoryManager GameObject

| Field             | Value                              |
|-------------------|------------------------------------|
| Item Catalog      | `MainCatalog` (drag từ Project)    |
| Use Mock Data     | ✅                                 |
| Current User Id   | `user_default`                     |

> ⚠️ Nếu `Item Catalog` để trống → Console log error đỏ: `Item Catalog is MISSING!` và toàn bộ inventory UI sẽ vỡ.

### InteractionManager GameObject

| Field                 | Value                                  |
|-----------------------|----------------------------------------|
| Grow Icon Ui Image    | (gán Image của Grow_Icon_UI trên Canvas) |
| Default Grow Icon     | (gán 1 sprite mặc định)                |

---

## 6. Verify Plot wiring / Kiểm tra wiring của Plot

Mỗi plot trong scene cần:

1. **PlotController component** với `_plotId` set theo pattern `plot_0`, `plot_1`, …, `plot_8` (khớp với `MockGardenService.SeedPlots()`).
2. **PlotView component** với cùng `_plotId`.
3. **BoxCollider2D** (được PlotController require).

Mở **GardenPresenter GameObject** và verify list `_plotViews` chứa đủ **9 PlotView** references. Drag từng Plot GameObject vào list.

---

## 7. Verify SwipeInteractionHandler / Kiểm tra swipe tool

Nếu scene có GameObject với `SwipeInteractionHandler`:

| Field                | Value                                   |
|----------------------|-----------------------------------------|
| Current Action Type  | `WATER` (string từ `CareActionType.Water`) |
| Consumable Item Id   | `item_water` (khớp Item.Id trong catalog) |
| Plot Layer           | (chọn layer Plot)                       |
| Main Camera          | (gán Camera chính, hoặc để trống — auto-find) |

> Nếu muốn tool tưới đổi thành fertilizer: đổi cả 2 field — `currentActionType = "FERTILIZE"` và `consumableItemId = "item_fertilizer"`.

---

## 8. Smoke test / Test nhanh

Vào Play Mode và kiểm tra:

1. **Console log** không có error đỏ — chỉ có info logs từ `[InventoryManager]` / `[GardenManager]`.
2. Click vào **Bag icon** → mở Inventory UI → thấy 4 entries:
   - Hạt giống Hoa Hướng Dương ×10
   - Hạt giống Hoa Hồng ×5
   - Bình tưới ×20
   - Phân bón ×5
3. Click vào seed sunflower → nút **Use** sáng lên → click Use → bag đóng + Grow_Icon_UI đổi sang icon green.
4. Click 1 plot bất kỳ → cây sunflower spawn → inventory entry giảm về ×9.
5. Console hiển thị: `[MockGardenService] PLANT 'flower_sunflower' on plot 'plot_X'`.
6. Plot đầu tiên (`plot_0`) đã có sẵn 1 sunflower từ mock data — verify nó hiển thị ngay từ đầu.

---

## 9. Troubleshooting / Xử lý sự cố

### Lỗi: `Reference ID 'item_water' not found in catalog`
→ Bạn quên thêm `Item_Water_Data` vào `MainCatalog.AllItems`. Quay lại bước 4.

### Lỗi: `PLANT failed — FlowerTemplate 'X' not in mock catalog`
→ Field `Id` trong `Seed_Green_Data.asset` không khớp với key trong `MockGardenService._flowerTemplates`. Đảm bảo nó là `flower_sunflower` hoặc `flower_rose`, không phải `seed_1` / `sunflower_01` từ schema cũ.

### Lỗi: `[PlotView] No ItemDataSO in catalog for FlowerTemplate 'flower_sunflower'`
→ MainCatalog thiếu Seed_Green_Data. Quay lại bước 4.

### Inventory UI hiện icon trắng cho water/fertilizer
→ Bạn chưa gán `Icon` sprite trong Item_Water_Data / Item_Fertilizer_Data. Quay lại bước 3.

### Seed_Green_Data Inspector hiện toàn fields với giá trị mặc định
→ Unity chưa re-serialize asset. Click vào asset → trong Inspector click **3-dot menu → Reset** thì sẽ KHÔNG ổn (sẽ mất gán icon/prefab). Thay vào đó: click asset → sửa 1 field nhỏ → click ra ngoài → `Ctrl + S` để Unity ghi lại YAML.

---

## 10. Quick reference / Tham chiếu nhanh

**Reference IDs phải khớp giữa code và Editor:**

| Reference ID        | Type        | Where defined                                       |
|---------------------|-------------|-----------------------------------------------------|
| `flower_sunflower`  | Seed        | `MockGardenService.SeedFlowerTemplates()`           |
| `flower_rose`       | Seed        | `MockGardenService.SeedFlowerTemplates()`           |
| `item_water`        | Consumable  | `MockInventoryService` + `MockGardenService.SeedConsumables()` |
| `item_fertilizer`   | Consumable  | `MockInventoryService` + `MockGardenService.SeedConsumables()` |
| `item_pesticide`    | Consumable  | `MockGardenService.SeedConsumables()`               |

**CareActionType constants** (dùng trong `SwipeInteractionHandler.currentActionType`):
- `PLANT`
- `WATER`
- `FERTILIZE`
- `PESTICIDE`

---

## 11. (Optional) FlowerTemplateSO assets

`FlowerTemplateSO` là ScriptableObject để lưu **client-side balancing data** (stage thresholds, model keys). Hiện tại data này hardcoded trong `MockGardenService.SeedFlowerTemplates()` → chưa cần tạo SO ngay.

Khi backend metadata endpoint sẵn sàng và muốn tách balancing data ra Editor, tạo SO mới:
- **Right-click trong `Assets/_Project/Scripts/Data/` → Create → EcoGame → Garden → Flower Template**
- Set `Id = flower_sunflower`, điền Stages (Level / XpRequired / ModelKey).
- Update `MockGardenService` để load từ `FlowerTemplateSO` thay vì hardcode.
