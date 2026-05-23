# Plan — DB Schema Alignment (Phase 1: Refactor existing Garden + Inventory)

**Status:** Cooking
**Mode:** Hard (auto)
**Test:** Default
**Mapping style:** **Pure Rename** (pivot after SIMPLIFY signal at 8-file edit threshold — DTO/Mapper layer was premature abstraction for a small team / REST client; Domain entities double as DTOs)
**Out of scope:** FocusSession, RefreshToken, API config, Auth/User profile UI, Decor UI — defer sang `/ck:plan` riêng

---

## 1. Mục tiêu (Goal)
Align toàn bộ Domain layer (Garden + Inventory) sang DB schema mới (`skills/DATABASE_SCHEMA.md`), giữ behavior identical (Optimistic UI + planting + watering vẫn chạy).

## 2. Mapping (Old → New)

| Old C# | New C# | Lý do |
|---|---|---|
| `PlantDefinition` | `FlowerTemplate` | Match DB table `FlowerTemplate`. Bỏ `WateringXp/FertilizingXp/Cooldown` (chuyển sang `Item`). Thêm `BasePrice`, `ImageUrl`, `SynergyId`. Giữ `Stages` (client-side balancing config). |
| `PlantState` | `PlantedFlower` | Promote thành top-level entity với `Id`, `UserId`, `FlowerTemplateId`, `PlantedAt`. |
| `PlotState` | `Plot` | Rename. Thêm `GardenId`. Giữ embedded `CurrentPlant` ở Domain (cho UI ease) — DTO sẽ flatten thành `PlantedFlowerId` FK. |
| `ItemDefinition` | `Item` (consumable only) + `FlowerTemplate` (seed) + `Decor` (decor) | Schema mới tách 3 bảng. Domain giữ `ItemCategory` enum để discriminate ở `InventoryItem` polymorphic. |
| `InventoryItem { ItemId, Quantity }` | `InventoryItem { FlowerTemplateId?, ItemId?, DecorId?, Quantity, Category }` | Polymorphic 3 nullable refs, match DB. |
| ❌ | `User` (stub: Id, Username, Currency, Level) | Cần FK reference. UI/Auth defer. |
| ❌ | `UserGarden { Id, UserId, GardenName }` | Wrapper. Hiện game dùng 1 garden mặc định. |
| ❌ | `UserInventory { Id, UserId, CurrentSlots }` | Wrapper. |
| ❌ | `Synergy { Id, Name, XpPlus, CooldownMinus }` | Reference từ FlowerTemplate. |
| ❌ | `Decor { Id, Name, Price, ImageUrl }` | Stub Domain only. |

## 3. Phases (collapsed after SIMPLIFY pivot — phase docs inlined here, no per-phase files needed)

| # | Scope | Status |
|---|---|---|
| 01 | Domain entities (new + renamed) — User, Synergy, FlowerTemplate, PlantedFlower, Plot, UserGarden, Item, Decor, UserInventory, polymorphic InventoryItem. Delete legacy PlantDefinition/PlantState/PlotState. | In Progress |
| 02 | Services + interfaces — IGardenService, IInventoryService, MockGardenService, MockInventoryService updated to new types | TODO |
| 03 | ScriptableObjects — rename PlantDataSO → FlowerTemplateSO; adapt ItemDataSO to wrap FlowerTemplate/Item/Decor via discriminator | TODO |
| 04 | Application + Presentation — GardenManager, InventoryManager, PlotController, GardenPresenter, PlotView, PlantView, InventoryPresenter | TODO |
| 05 | Unity config guide + project_memory.md update | TODO |

## 4. Architectural Invariants (must hold throughout)
- **Domain purity:** no `UnityEngine` reference in `*/Domain/*.cs` (only `[Serializable]` attribute from System).
- **DTO ≡ DB:** every DTO field 1:1 with DB column name (PascalCase C# convention but mapped via attribute later).
- **Mapper at boundary:** mock services convert DTO ↔ Domain.
- **Optimistic UI preserved:** `OptimisticPlant` flow + rollback intact.
- **No hardcoded fallback IDs in production logic.**

## 5. Risks (NOTED)
1. **SO asset GUID:** existing `Seed_Green_Data.asset` / `Seed_Blue_Data.asset` reference `ItemDataSO`. Class kept (not deleted) → GUIDs preserved. User chỉ cần re-config fields, không phải re-create asset.
2. **`PlantId` semantic shift:** Mock service dùng `"sunflower_01"` / `"rose_01"` làm plant ID (different from seed ID). New `PlantedFlower.FlowerTemplateId` should match seed item's `FlowerTemplate.Id`. Cleanup mapping in Mock.
3. **XP/Cooldown source:** moved from `FlowerTemplate` (old `PlantDefinition`) to `Item`. Mock fertilize/water logic must look up Item, not Plant.

## 6. After cook
Bắt buộc: cập nhật `docs/project_memory.md` + viết Unity config guide.
