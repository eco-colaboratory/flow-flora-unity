# Phase 4: Presentation

## Requirements

Harvest Mode is activatable from the toolbar; plots visually clear on harvest; inventory "All" tab shows yield items; Use button is already disabled for HarvestProduct with no code change.

## Steps

1. **Toolbar/HUD** — Find the MonoBehaviour that calls `SelectPlantMode` / `SelectCareMode` (search call sites). Add a Harvest button that calls `_interactionManager.SelectHarvestMode()`. Follow the exact pattern of existing mode buttons.

2. **`InventoryView.cs`** — No tab change needed. Add inline comment at line 65–67 tab registration:
   `// HarvestProduct items intentionally not tabbed — visible in All only (MVP).`
   Add inline comment at `_useButton.SetEnabled(...)` line:
   `// HarvestProduct: Use disabled by design — no consumption use case at MVP.`

3. **`GardenPresenter.cs`** — In `HandleActionSynced` (or equivalent), add early return for HARVEST to prevent `PlayCareEffect` being called on a cleared plot:
   ```csharp
   if (actionType == CareActionType.Harvest) return;
   ```

4. **(P2, optional) `PlotView.cs` — `PlayHarvestEffect()`** — Triggered in `OptimisticHarvest` *before* `plot.Clear()`, not in HandleActionSynced. Plays a scale+fade tween on `_currentPlantInstance`. If no tween library is present, use a simple coroutine. Skip entirely if no animation asset is available — add `// TODO: P2 harvest effect` placeholder in `OptimisticHarvest`.

5. **Smoke test in Play Mode** — Enter Harvest Mode → tap/swipe a fully-grown plot → confirm: plot goes empty, inventory "All" tab shows harvest item, Use button disabled for that item. Plant a new seed on the just-harvested plot — confirm planting still works.

## Success Criteria

- Harvest toolbar button sets `InteractionManager.CurrentMode == Harvesting`.
- Fully-grown plot: swipe/tap → empty soil, inventory "All" tab count +1.
- Sub-max plot: swipe/tap in Harvest Mode → no state change, no crash.
- HarvestProduct item: visible in "All" tab, invisible in Seed/Consumable/Decor tabs, Use button disabled.
- `HandleActionSynced` does not null-ref when processing a HARVEST sync event.
- Re-planting on a just-harvested plot works correctly.

## Risks

- Toolbar MonoBehaviour name unknown — locate via `SelectPlantMode` call-site grep before starting.
- `PlotView._currentPlantInstance` must be captured before `plot.Clear()` if P2 effect is implemented, since `Refresh()` destroys it immediately after.
