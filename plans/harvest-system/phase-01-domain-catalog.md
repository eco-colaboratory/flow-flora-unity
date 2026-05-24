# Phase 1: Domain & Catalog

## Requirements

All domain types and ScriptableObject infrastructure needed to represent a HarvestProduct item exist and compile cleanly. Zero UnityEngine references introduced in Domain-layer files.

## Steps

1. **`ItemCategory.cs`** — Add `HarvestProduct` as the last value in the enum (after `Decor`). Appending preserves Unity's serialised integer ordinals for existing assets.

2. **`FlowerTemplate.cs`** — Add `public string HarvestProductId { get; private set; }` property. Extend the `Create(...)` factory with a `string harvestProductId` parameter. Update all 3 `FlowerTemplate.Create(...)` call sites in `MockGardenService.SeedFlowerTemplates()` (or `FetchGardenDataAsync()`) to pass the new IDs: `"harvest_sunflower_bloom"`, `"harvest_rose_bloom"`, `"harvest_tulip_bloom"` (tulip gets a placeholder ID — no asset needed for tulip yet).

3. **`InventoryItem.cs`** — Add `public bool IsHarvestProduct => Category == ItemCategory.HarvestProduct;` convenience property. Add static factory:
   ```csharp
   public static InventoryItem ForHarvestProduct(string itemId, int qty, ItemDataSO data) =>
       new InventoryItem { ItemId = itemId, Category = ItemCategory.HarvestProduct, Quantity = qty, Data = data };
   ```
   Extend `GetReferenceId()` switch with `case ItemCategory.HarvestProduct: return ItemId;`.

4. **`CareAction.cs`** — Add `public const string Harvest = "Harvest";` to the `CareActionType` static class.

5. **`ItemDataSO.cs`** — No code change needed; the `category` serialised field already accepts any `ItemCategory` value including `HarvestProduct` after step 1.

6. **Unity Editor (manual config step)** — Create two `ItemDataSO` assets:
   - `Assets/_Project/Scripts/Data/harvest_sunflower_bloom.asset` — `itemId = "harvest_sunflower_bloom"`, `category = HarvestProduct`, `displayName = "Bong Huong Duong"`.
   - `Assets/_Project/Scripts/Data/harvest_rose_bloom.asset` — `itemId = "harvest_rose_bloom"`, `category = HarvestProduct`, `displayName = "Bong Hoa Hong"`.
   Add both to `MainCatalog.asset`'s `AllItems` list. Without this, icons/names will be missing in Play Mode but logic will not crash (LocalGrantHarvestItem logs a warning on null data).

## Success Criteria

- Project compiles with zero errors after code changes.
- `ItemCategory.HarvestProduct` is resolvable from all layers.
- `FlowerTemplate.Create("t", "T", "seed_t", 3, "harvest_t_bloom").HarvestProductId == "harvest_t_bloom"`.
- `InventoryItem.ForHarvestProduct("harvest_sunflower_bloom", 1, null).IsHarvestProduct == true`.
- `InventoryItem.ForHarvestProduct(...).GetReferenceId() == "harvest_sunflower_bloom"` (not null).
- `CareActionType.Harvest == "Harvest"`.
- All existing `FlowerTemplate.Create` call sites in MockGardenService compile with the new signature.

## Risks

- **Enum ordinal shift:** Inserting `HarvestProduct` before `Decor` would shift Decor's integer value and corrupt existing `.asset` files. Mitigation: always append after the last existing value.
- **Factory call sites:** `FlowerTemplate.Create` is called in 3 places in MockGardenService. Updating the factory without updating call sites causes a compile error — fix all in one edit.
