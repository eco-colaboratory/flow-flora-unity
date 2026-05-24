# Phase 2: Mock Service & InventoryManager

## Requirements

InventoryManager can grant and revoke harvest-product items (including first-ever entries that don't exist in the list yet). MockGardenService validates and acknowledges HARVEST actions, throwing on business-rule failure so the optimistic rollback trigger fires correctly.

## Steps

1. **`InventoryManager.cs` — `LocalGrantHarvestItem`**
   Add method:
   ```csharp
   public void LocalGrantHarvestItem(string harvestProductId, int qty)
   {
       var existing = _items.FirstOrDefault(i => i.ItemId == harvestProductId);
       if (existing != null)
       {
           existing.AddQuantity(qty);
       }
       else
       {
           _itemDataLookup.TryGetValue(harvestProductId, out var data);
           if (data == null)
               Debug.LogWarning($"[InventoryManager] No ItemDataSO found for '{harvestProductId}' — item granted with null data.");
           _items.Add(InventoryItem.ForHarvestProduct(harvestProductId, qty, data));
       }
   }
   ```
   Key difference from `LocalAddItem`: creates a new entry when none exists.

2. **`InventoryManager.cs` — `LocalRevokeHarvestItem`**
   Add method:
   ```csharp
   public void LocalRevokeHarvestItem(string harvestProductId, int qty) =>
       LocalRemoveItem(harvestProductId, qty);
   ```
   Delegates to `LocalRemoveItem` which already handles zero-quantity pruning.

3. **`MockGardenService.cs` — add `case CareActionType.Harvest:`**
   In `SyncBatchActionsAsync`'s switch block, add:
   ```csharp
   case CareActionType.Harvest:
       TryHarvest(plot, action);
       break;
   ```

4. **`GardenData.cs` (or `MockGardenService.FetchGardenDataAsync`) — deep-copy plots**
   The root cause of the shared-reference problem: `GardenData` stores the same `List<GardenPlot>` reference that `MockGardenService._plots` holds. Fix: make `GardenData` store a **new list with cloned plot objects** so `GardenManager.Plots` and `MockGardenService._plots` are independent.
   - Option A (preferred): In `GardenData` constructor, copy: `Plots = plots.Select(p => p.DeepCopy()).ToList();`. Add `DeepCopy()` to `GardenPlot` — returns a new instance with the same `PlotId` and a cloned `CurrentPlant` (or null). Domain layer, no UnityEngine refs needed.
   - Option B: In `MockGardenService.FetchGardenDataAsync`, pass a new list to GardenData: `return Task.FromResult(new GardenData(_plots.Select(p => p.DeepCopy()).ToList(), _templates));`. Mock-only change, no domain change.
   Choose Option A for cleaner architecture — `GardenData` should always own its data.

5. **`MockGardenService.cs` — implement `TryHarvest`**
   With the deep-copy fix in place, `plot.IsEmpty` in the mock is independent of the client state:
   ```csharp
   private void TryHarvest(GardenPlot plot, CareAction action)
   {
       if (plot.IsEmpty)
           throw new InvalidOperationException($"[MockGardenService] HARVEST rejected: plot {plot.PlotId} is empty.");
       plot.Clear();
       Debug.Log($"[MockGardenService] HARVEST confirmed for plot {plot.PlotId}");
   }
   ```

## Success Criteria

- `LocalGrantHarvestItem("harvest_sunflower_bloom", 1)` on an empty `_items` list → `Items` has exactly 1 entry, `Quantity == 1`.
- `LocalGrantHarvestItem` called twice → `Quantity == 2`, still 1 entry.
- `LocalRevokeHarvestItem("harvest_sunflower_bloom", 2)` → entry is removed from `Items`.
- After deep-copy fix: `SyncBatchActionsAsync([CareAction("plot_1", "Harvest")])` on a plot that is occupied in mock's own state → debug log fires, no exception.
- Simulating an empty-plot harvest action → `InvalidOperationException` thrown → `OptimisticHarvest` rollback fires.
- No compile errors.

## Risks

- **`GardenPlot.DeepCopy()` must be added:** This is a new domain method. It must copy `PlotId` and clone `CurrentPlant` (or null) without any UnityEngine references.
- **`_itemDataLookup` missing harvest IDs:** If Phase 1 Editor assets aren't created yet, `LocalGrantHarvestItem` grants with `null` data — item appears in inventory but renders blank. Acceptable during development.
