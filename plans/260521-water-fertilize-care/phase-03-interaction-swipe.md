# Phase 3: Interaction & Swipe Input

## Requirements

Players must be able to switch to a Fertilizing interaction mode in `InteractionManager` (analogous to the existing Watering mode), and swiping across plot tiles in either care mode must trigger the corresponding optimistic care method on each touched plot. All input must use the Unity New Input System exclusively; legacy input calls are forbidden.

## Steps

1. Extend the interaction mode enum in `InteractionManager` to include a Fertilizing value; update every mode-switch site (conditionals, UI binding, mode validation) to handle the new value without breaking Planting or Watering behaviour.
2. Add a Fertilizing mode activation path in `InteractionManager` that sets the active mode and notifies any registered listeners (e.g. toolbar UI) via the existing event pattern, mirroring how Watering mode is activated today.
3. At gesture start (`StartSwipe`), capture `InteractionManager.CurrentMode` into a local field and use only that value for the entire swipe — mid-gesture toolbar changes must not mix water/fertilize/plant actions.
4. Update `SwipeInteractionHandler` so the captured mode dispatches each newly touched plot to `OptimisticWater` or `OptimisticFertilize` (or planting flow when in Planting mode); no inline XP/cooldown logic in the handler.
5. Ensure swipe deduplication within a single gesture: re-entering a plot in the same swipe must not fire a second care action; keep the existing per-gesture plot set.
6. Wire the Fertilizing mode toggle button in the garden toolbar to `InteractionManager` via the New Input System or UI Toolkit event callbacks; confirm Watering and Planting toggles still work.
7. Add touch/pointer support alongside mouse in `SwipeInteractionHandler` using New Input System (`Touchscreen` / `Pointer`) — mobile is the target platform.
8. Validate that all touch/pointer input bindings reference New Input System action assets and that no `UnityEngine.Input` calls are introduced in any modified file.

## Success Criteria

- Switching to Fertilizing mode in the UI changes the `InteractionManager` active mode to Fertilizing without affecting Watering or Planting mode state.
- Swiping across two occupied plots in Watering mode calls `OptimisticWater` exactly once per plot per gesture.
- Swiping across two occupied plots in Fertilizing mode calls `OptimisticFertilize` exactly once per plot per gesture.
- Re-entering a plot mid-swipe does not trigger a duplicate care action.
- Switching modes while a swipe is in progress does not produce an inconsistent state or error.
- No `UnityEngine.Input` references appear in any file touched by this phase.

## Risks

- `InteractionManager` may use a simple boolean flag for mode today rather than an enum; converting it is low risk but requires touching all conditional branches — enumerate them all before editing.
- `SwipeInteractionHandler` currently calls a `PlayCareEffect` stub; this stub's signature must be compatible with the dispatch approach chosen in Phase 4, or it needs to be left as a no-op placeholder until Phase 4 completes.
