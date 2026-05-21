# Phase 4: Presentation & Feedback

## Requirements

After a care action is applied, players must see a visual effect on the affected plot and receive clear, per-plot feedback indicating whether the action is available or on cooldown. `PlotView` is the sole presentation component responsible for both the care animation/particle trigger and the cooldown hint display, keeping the Presentation layer decoupled from Application logic.

## Steps

1. Implement the watering visual effect trigger in `PlotView`: listen for a watering-applied event (or state-change notification from `GardenPresenter`) and play the water care animation or particle; replace the existing `PlayCareEffect` stub with a real dispatch to this handler.
2. Implement the fertilizing visual effect trigger in `PlotView` following the same pattern as watering; ensure the two effects are visually distinct so the player can tell which action was performed.
3. Add a cooldown hint indicator to each `PlotView` — a simple overlay or icon — that is visible when the plot is within its watering or fertilizing cooldown and hidden when the action is available; the indicator must not query cooldown logic directly but instead react to data pushed by `GardenPresenter`.
4. Update `GardenPresenter` to subscribe to `GardenManager.OnGardenStateUpdated` and push cooldown-availability state (available / water-cooling / fertilize-cooling / both-cooling) to each `PlotView` on every update — including rollback paths that must clear premature cooldown hints.
5. Ensure all UI elements introduced in this phase use UI Toolkit (UXML/USS) for overlay/icon components and Unity Animation or Particle System for in-world plot effects; no legacy UI components.
6. Test that the feedback states are correct across the four scenarios: both actions available, only watering on cooldown, only fertilizing on cooldown, and both on cooldown.

## Success Criteria

- Performing a successful swipe-water action plays the watering visual effect on each affected plot within the same frame the optimistic update is applied.
- Performing a successful fertilize swipe plays a visually distinct fertilizing effect on affected plots.
- A plot whose watering cooldown is active shows the cooldown hint indicator; the indicator disappears once the cooldown elapses (observable by setting a short test cooldown duration in `PlantDefinition`).
- A rollback (simulated server rejection) removes any optimistic visual state and hides the cooldown hint if it was shown prematurely.
- No `GetComponent` calls appear in `Update`; all component references are cached in `Awake`/`Start`.
- No legacy `UnityEngine.UI` components are introduced.

## Risks

- `GardenPresenter` may not currently have per-plot state-push granularity; if it broadcasts a single garden-wide refresh, adding per-plot cooldown state may require refactoring the presenter-to-view binding; assess before starting this phase.
- Particle or animation asset creation is a content task that may not be complete by the time code is ready; use placeholder effects (colour flash or scale pulse) so the logic can be verified independently of art assets.
