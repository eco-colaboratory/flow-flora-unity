# Phase 3: Application Layer — OptimisticHarvest + Interaction Routing

## Requirements

Players can swipe a fully-grown plot while in Harvest Mode to immediately clear the plant, receive yield in inventory, and sync to the mock server — with full rollback on failure. Tap-on-plot in Harvest Mode also triggers harvest (PlotController path). `SwipeInteractionHandler` correctly routes harvest swipes instead of queuing a care CareAction batch.

## Steps

1. **`InteractionManager.cs` — add `Harvesting` to enum**
   In the `InteractionMode` enum, add `Harvesting` after `Decorating` (or the last existing value). Do not insert before existing values.

2. **`InteractionManager.cs` — add `SelectHarvestMode()`**
   ```csharp
   public void SelectHarvestMode()
   {
       CurrentMode = InteractionMode.Harvesting;
       SelectedSeedId = null;
       SelectedCareType = null;
   }
   ```
   No additional state needed — the harvest product ID is resolved at action time from the template.

3. **`GardenManager.cs` — add `OptimisticHarvest(string plotId)`**
   Mirror the structure of `OptimisticPlant` exactly:
   ```csharp
   public async Task OptimisticHarvest(string plotId)
   {
       var plot = Plots.FirstOrDefault(p => p.PlotId == plotId);
       if (plot == null) { Debug.LogWarning($"Plot {plotId} not found"); return; }
       if (plot.IsEmpty) { Debug.LogWarning($"Plot {plotId} is empty — nothing to harvest"); return; }

       // Max-stage guard — GrowthStages is a count (1-indexed), CurrentStage is 1-indexed.
       // Guard: CurrentStage >= GrowthStages means the plant is at or past the final stage.
       var template = _flowerTemplates[plot.CurrentPlant.TemplateId];
       if (plot.CurrentPlant.CurrentStage < template.GrowthStages)
       {
           Debug.LogWarning($"Plot {plotId} is not fully grown (stage {plot.CurrentPlant.CurrentStage}/{maxStage})");
           return;
       }

       // Snapshot for rollback
       var plantSnapshot = plot.CurrentPlant;
       var harvestProductId = template.HarvestProductId;

       // Optimistic update
       plot.Clear();
       _inventoryManager.LocalGrantHarvestItem(harvestProductId, 1);

       // Sync
       var action = CareAction.Create(plotId, CareActionType.Harvest);
       try
       {
           await _gardenService.SyncBatchActionsAsync(new List<CareAction> { action });
           Debug.Log($"Harvest synced for plot {plotId}");
       }
       catch
       {
           // Rollback
           plot.Plant(plantSnapshot);
           _inventoryManager.LocalRevokeHarvestItem(harvestProductId, 1);
           Debug.LogWarning($"Harvest rolled back for plot {plotId}");
       }
   }
   ```
   **Read `Plot.cs` before coding rollback.** If `Plot.Plant(PlantedFlower)` accepts an existing instance unchanged — use it directly. If it re-initialises stage, add `Plot.RestoreFlower(PlantedFlower snapshot)` that bypasses stage reset, and use that for rollback only.

4. **`SwipeInteractionHandler.cs` — mode-aware routing**
   At the beginning of `SendBatchActions()` (or the equivalent method that fires after a swipe batch is collected), add:
   ```csharp
   if (InteractionManager.Instance.CurrentMode == InteractionMode.Harvesting)
   {
       foreach (var plotView in _swipedPlots)
           _ = GardenManager.Instance.OptimisticHarvest(plotView.PlotId);
       _swipedPlots.Clear();
       return;
   }
   ```
   This early-return means harvest swipes never enter the existing CareAction batch path. The exact field name for the collected plots (`_swipedPlots`, `_trackedPlots`, etc.) must be confirmed by reading `SwipeInteractionHandler.cs` before writing this step.

5. **`PlotController.cs` — add `Harvesting` case and `HandleHarvest`**
   In `OnPlotTapped` switch, add:
   ```csharp
   case InteractionMode.Harvesting:
       HandleHarvest(plotId);
       break;
   ```
   Add private method:
   ```csharp
   private async void HandleHarvest(string plotId)
   {
       await _interactionManager.GetGardenManager().OptimisticHarvest(plotId);
       _plotView.Refresh(plotId);
   }
   ```

## Success Criteria

- `InteractionManager.SelectHarvestMode()` sets `CurrentMode == InteractionMode.Harvesting`.
- Calling `OptimisticHarvest("plot_1")` on a fully-grown, occupied plot: plot becomes empty, `InventoryManager.Items` contains a HarvestProduct entry.
- Calling `OptimisticHarvest` on an empty plot: warning logged, state unchanged.
- Calling `OptimisticHarvest` on a sub-max-stage plot: warning logged, state unchanged.
- Simulating sync failure (mock throws): plot is restored with `plantSnapshot`, inventory yield item is removed.
- Swiping in Harvest Mode routes to `OptimisticHarvest`, NOT to the care-action batch path.
- Tapping a plot in Harvest Mode routes to `HandleHarvest`.

## Risks

- **`Plot.Plant(snapshot)` reinitialises stage:** If `Plot.Plant` calls `PlantedFlower.Create(...)` rather than accepting the existing instance, rollback will reset `CurrentStage` to 0. Read the `Plot.Plant` signature before Phase 3 begins.
- **`async void HandleHarvest`:** Exceptions inside `OptimisticHarvest` not caught internally will be swallowed at the `PlotController` boundary. All exception paths inside `OptimisticHarvest` must be try/caught and logged before surfacing.
- **SwipeInteractionHandler field names:** `_swipedPlots` is assumed — read `SwipeInteractionHandler.cs` for the actual collection name before writing the mode-gate branch.
- **`GardenPresenter.HandleActionSynced`:** This presenter method calls `view.PlayCareEffect(actionType)` for all synced actions. When `actionType == "Harvest"`, the plot view no longer has a live plant. Add a guard: `if (actionType == CareActionType.Harvest) return;` at the top of `HandleActionSynced` (or wherever the care effect dispatch is) to prevent a null-ref call on an already-cleared plot.
