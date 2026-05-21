# Phase 2: Optimistic Care Actions (GardenManager)

## Requirements

`GardenManager` must expose two new optimistic methods — one for watering and one for fertilizing — that mirror the existing `OptimisticPlant` pattern. Each method immediately applies the XP reward and updates local plant state, queues a `CareAction` for background batch sync, and handles server rejection by rolling back the local change. The broken `ApplyFertilizerEffect` stub must be replaced with a properly named method that initiates the fertilizing flow.

## Steps

1. Audit all callers of `ApplyFertilizerEffect` across the codebase; rename/replace it with a method that correctly initiates the fertilizing flow by delegating to the new optimistic fertilize path instead of containing stub logic.
2. Implement `OptimisticWater` in `GardenManager`: run the `CanWater` guard, reject silently if cooling down, otherwise immediately credit 20 XP to the plant's local state, record the current timestamp on `PlantState`, and enqueue a `WATER` `CareAction` for the batch sync queue.
3. Implement `OptimisticFertilize` in `GardenManager` following the same structure as `OptimisticWater` but crediting 50 XP, recording the fertilize timestamp, and verifying that at least one fertilizer item is present in inventory before proceeding (consume it optimistically).
4. Extend the existing rollback handler (currently used by `OptimisticPlant`) to cover watering and fertilizing rollbacks: on server rejection, reverse the XP credit, clear the recorded timestamp, refund fertilizer if needed, then invoke `OnGardenStateUpdated` (same event as optimistic success) so `GardenPresenter`/`PlotView` refresh cooldown hints immediately.
5. Ensure `SyncBatchActionsUseCase` / mock sync returns enough per-action outcome for `GardenManager` to roll back only failed plots in a batch (do not reject the entire batch because one plot is on cooldown).
6. Add guard-check logging at the point where `CanWater`/`CanFertilize` returns false, producing a clear editor console message that includes the remaining cooldown duration (useful during development and QA).

## Success Criteria

- Calling the optimistic water method on an eligible plot immediately increments that plant's XP by 20 in the local state without waiting for the sync response.
- Calling the optimistic water method on a plot still within cooldown produces no state change and no queued action.
- After a simulated server rejection, the plant's XP and timestamp revert to their pre-call values.
- Calling the optimistic fertilize method on a plot with no fertilizer items in inventory produces no state change.
- After a successful fertilize optimistic call, the fertilizer item count in inventory is decremented by one immediately.
- After a server rejection of a fertilize action, the fertilizer item is returned to inventory.
- No compilation errors; `ApplyFertilizerEffect` stub is fully replaced with no remaining dead references.

## Risks

- If `SyncBatchActionsUseCase` does not return per-action results today, it must be extended before rollback can target individual plots; scope this carefully to avoid breaking the existing planting sync path.
- Consuming a fertilizer item optimistically requires the Inventory system to expose a synchronous decrement; verify this API exists before Phase 2 begins (see Inventory System in `project_memory.md`).
