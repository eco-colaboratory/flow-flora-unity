# Plan: Watering & Fertilizing Care Actions

Status: 🟡 In Progress
Date: 2026-05-21
Mode: Hard

## Overview

Implement the Watering (20 XP) and Fertilizing (50 XP) care actions for planted flowers, with per-plant independent cooldowns, swipe mini-game interaction, optimistic client-side prediction mirroring the existing `OptimisticPlant` pattern, and mock server-side cooldown validation. This plan covers the full Clean Architecture stack from domain rules through to presentation feedback.

## Phases

- [ ] Phase 1: Domain & Cooldown Rules — Define cooldown fields on domain entities, implement `CanWater`/`CanFertilize` guards, and add server-side cooldown validation to `MockGardenService`.
- [ ] Phase 2: Optimistic Care — Add `OptimisticWater` and `OptimisticFertilize` methods to `GardenManager`, wire the existing `SyncActions` batch path through these optimistic helpers, and rename/fix the `ApplyFertilizerEffect` stub.
- [ ] Phase 3: Interaction & Swipe Input — Extend `InteractionManager` with a Fertilizing mode, update `SwipeInteractionHandler` to route swipe events through the optimistic care methods, and bind all input via the New Input System.
- [ ] Phase 4: Presentation & Feedback — Drive visual care effects and cooldown hint display from `PlotView`, ensuring players receive clear per-plot feedback for both available and cooling-down states.
- [ ] Phase 5: Inventory Integration & Docs — Consume fertilizer items from inventory during the fertilize flow, record cooldown timestamps on `PlantState`, write the bilingual `implementation_guide.md`, and update `project_memory.md`.

## Research Summary

**Primary approach chosen:** Mirror the existing `OptimisticPlant` pattern. Two new optimistic methods (`OptimisticWater` / `OptimisticFertilize`) are added to `GardenManager`. Each method checks a guard (`CanWater` / `CanFertilize`) derived from `PlantDefinition` cooldown seconds and the last-action timestamps stored on `PlantState`. On success the client applies XP immediately and queues a `CareAction` for background batch sync. `MockGardenService` enforces cooldown on the server side and returns a failure result if called too early. `InteractionManager` gains a Fertilizing mode (alongside the existing Watering mode) to keep the tool-selection model consistent. Swipe input remains in `SwipeInteractionHandler` but each swiped plot passes through the optimistic path before the batch sync call.

**Alternative rejected:** A standalone `PerformCareUseCase` tap-only path was considered. Rejected because it would duplicate the existing `SyncBatchActionsUseCase` path and bypass the swipe UX requirement. Swipe-driven batch interaction is kept.

## Dependencies

- `PlantDefinition` ScriptableObject must expose cooldown duration fields for watering and fertilizing (in seconds).
- `PlantState` domain entity must store last-action UTC timestamps for each care type.
- Inventory system must be queryable for fertilizer item count before the fertilize action is allowed.
- `ItemCatalogSO` / `ItemDataSO` must contain a fertilizer item definition.

## Risks

- HIGH: Cooldown guards must use a shared `ITimeProvider` in Domain and `MockGardenService` — ad-hoc `DateTime.Now` allows client clock skew to bypass checks; mitigation: inject one UTC provider in Phase 1.
- HIGH: `ApplyFertilizerEffect` is a stub with an unknown signature; if it has callers in other systems, renaming/replacing it could break builds; mitigation: audit all call sites before Phase 2 begins.
- MEDIUM: Swipe batch sync flushes all plots at once; if one plot fails cooldown validation the entire batch could be rejected; mitigation: MockGardenService validates each `CareAction` individually and returns partial success results.
- MEDIUM: `InteractionManager` mode enum is not designed for easy extension; adding Fertilizing mode may require touching multiple switch statements; mitigation: enumerate and update all mode-switch sites in Phase 3.
- LOW: Fertilizer inventory consumption and XP grant happen on the optimistic (client) path; rollback logic must also refund the consumed item; mitigation: implement rollback handler mirroring the seed-refund pattern from `OptimisticPlant`.
- LOW: Daily missions and speed-up mechanics reference watering/fertilizing intervals — these are out of scope but the cooldown data model must not make them impossible to add later; mitigation: store raw timestamps rather than computed booleans.

## Out of Scope (Future Work)

- Daily missions and speed-up / free-action tokens.
- Medicine / pesticide action.
- Weed clearing and pest-chasing mini-games.
- Synergy buffs between adjacent flower species affecting cooldown.
- Weather API influence on care cooldowns.
