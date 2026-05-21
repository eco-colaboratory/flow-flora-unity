# Phase 5: Inventory Integration & Documentation

## Requirements

The fertilizer item must be correctly consumed from the player's inventory as part of the fertilize flow (optimistic decrement on client, confirmed or refunded based on server result), the implementation is verified end-to-end in the Unity Editor, and all developer documentation is written and committed: a bilingual `implementation_guide.md` (EN + VI) under `docs/water-fertilize-care/` and an update to `docs/project_memory.md` reflecting the new system status.

## Steps

1. Confirm the fertilizer item type is present in `ItemCatalogSO` and `ItemDataSO`; add a fertilizer item definition if absent, following the existing seed item pattern so no mock/fallback code is placed in scripts.
2. Verify the full end-to-end optimistic fertilize flow in the Unity Editor: switch to Fertilizing mode with one fertilizer in inventory, swipe a plot, confirm XP increments, fertilizer count decrements, visual effect plays, and cooldown hint appears.
3. Verify the rollback path: configure `MockGardenService` to force-reject fertilize actions, perform a swipe, confirm XP and fertilizer count revert and no cooldown hint is left visible.
4. Write `docs/water-fertilize-care/implementation_guide.md` in both English and Vietnamese covering: the optimistic care pattern, cooldown data model, `InteractionManager` mode design, swipe-to-care flow, rollback behaviour, and how to configure `PlantDefinition` cooldown values in the Unity Editor.
5. Update `docs/project_memory.md`: mark the Garden System's care actions status, add the new files created across Phases 1–5 to the Key Files list, and record the chosen architectural decisions (optimistic pattern, per-plant timestamps, Fertilizing mode in `InteractionManager`).
6. Conduct a final clean-build check: open the project in Unity, resolve any compiler warnings introduced by this feature, and confirm the Garden scene runs without errors in Play Mode.

## Success Criteria

- The Unity Editor Play Mode session shows: watering awards 20 XP per plant, fertilizing awards 50 XP and decrements fertilizer inventory by one, cooldown hints appear after each action, and both hints clear after the configured cooldown duration.
- Forcing a server rejection in `MockGardenService` produces a visible rollback with no orphaned UI state.
- `docs/water-fertilize-care/implementation_guide.md` exists, contains both English and Vietnamese sections, and covers all five topics listed in Step 4.
- `docs/project_memory.md` is updated with correct file paths and status for all new and modified files.
- Zero compiler errors and zero new compiler warnings in a clean Unity build.

## Risks

- If `ItemCatalogSO` data structure differs from what the fertilize flow expects (e.g., missing item category or consume-flag), fixing it could affect the Inventory system; coordinate with any parallel Inventory work before editing shared ScriptableObject schemas.
- The bilingual guide depends on the developer having context from Phases 1–4; write it after all prior phases are verified working, not before, to ensure accuracy.
