# Plan: Harvest System

**Status:** ✅ Complete
**Date:** 2026-05-25
**Mode:** Hard

---

## Overview

Add a Harvest interaction mode that lets players swipe a fully-grown flower plot to remove the flower and receive a harvest-product item in their inventory, following the same OptimisticPlant pattern already established in GardenManager. Without this, the core game loop (plant → grow → harvest) has no exit.

## Phases

- [x] Phase 1: Domain & Catalog — Extend `ItemCategory`, `FlowerTemplate`, `InventoryItem`, `CareActionType`; create ItemDataSO harvest assets
- [x] Phase 2: Mock + InventoryManager — `LocalGrantHarvestItem`/`LocalRevokeHarvestItem`; `TryHarvest` in MockGardenService
- [x] Phase 3: Application — `OptimisticHarvest` in GardenManager; `Harvesting` mode in InteractionManager; swipe routing in SwipeInteractionHandler; `HandleHarvest` in PlotController
- [x] Phase 4: Presentation — Toolbar harvest button; verify inventory tab/Use-button behaviour; optional `PlayHarvestEffect`

## Research Summary

**Primary (Researcher A):** `OptimisticHarvest` mirrors `OptimisticPlant` exactly. `LocalAddItem` cannot create new entries — requires dedicated `LocalGrantHarvestItem`/`LocalRevokeHarvestItem`. Yield ID resolved client-side from `FlowerTemplate.HarvestProductId` before dispatch.

**Alternative (Researcher B):** `SwipeInteractionHandler` is mode-blind; `PlotController` switch needs a `Harvesting` case. `HarvestProduct` items will show in inventory "All" tab only — tab hardcoding at InventoryView lines 65–67 is intentional for MVP. `UseButton` is auto-disabled for HarvestProduct with no code change.

**Red-team review (BLOCK resolved):** 6 ACCEPTED findings incorporated into phase files below. Key fixes: SwipeInteractionHandler mode-gate added to Phase 3; max-stage guard corrected to use `template.GrowthStages - 1` (int field) not `Stages.Count - 1`; `TryHarvest` must throw on failure; `PlayHarvestEffect` triggered at optimistic time not in `HandleActionSynced`.

## Dependencies

- 2 new ItemDataSO assets (`harvest_sunflower_bloom`, `harvest_rose_bloom`) must be created manually in Unity Editor after Phase 1 compiles; gameplay logic will work (with warnings) without them but display names/icons will be missing.
- `FlowerTemplate.Create` signature change (adding `harvestProductId`) breaks all 3 call sites in `MockGardenService.SeedFlowerTemplates` — updated in the same Phase 1 step.

## Risks

- HIGH: `MockGardenService._plots` is returned by reference inside `GardenData` — shared state causes optimistic `plot.Clear()` to also clear the mock's copy. **Mitigation (Phase 2):** Add `GardenPlot.DeepCopy()` and make `GardenData` store an independent copy of the plots list. `TryHarvest` then validates its own unmodified state correctly.
- HIGH: `SwipeInteractionHandler.SendBatchActions()` currently has no mode awareness — without the Phase 3 mode guard, harvest swipes will be treated as generic care actions. **Mitigation:** Mode check added as first branch in `SendBatchActions`.
- MEDIUM: Max-stage guard must use `plot.CurrentPlant.CurrentStage >= template.GrowthStages - 1` (GrowthStages is a raw int on FlowerTemplate). Confirm indexing convention (0-based vs 1-based) by reading `PlantedFlower.CurrentStage` and mock seed data before writing the guard.
- MEDIUM: `LocalRevokeHarvestItem` delegates to `LocalRemoveItem` which removes zero-quantity entries. On rollback, the yield `InventoryItem` may already be gone if the player consumed it between harvest and rollback — acceptable edge case for mock.
- LOW: `GardenPresenter.HandleActionSynced` calls `PlayCareEffect(actionType)` for all synced actions. For HARVEST, the plant GameObject is already destroyed at optimistic time — calling `PlayCareEffect` on a null plot view must be guarded with a null check or a skip for HARVEST type.
- LOW: `PlotView._currentPlantInstance` is destroyed at harvest; next re-plant instantiates fresh — confirm `PlantView._currentState` is null on fresh component (no ghost sprite from prior stage).

## Out of Scope

- Yield quantity > 1 / yield variance by care history
- "Recently harvested" soil tint
- Shop/Economy integration
- Synergy bonuses on harvest yield
- Weed/pest system
- Dedicated HarvestProduct inventory tab
