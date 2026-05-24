# Spec: Harvest System

**Date:** 2026-05-25
**Status:** Draft

---

## Problem Statement

Plants grow to max stage via XP accumulation but nothing happens after that — the garden loop has no exit. Players cannot harvest mature flowers or receive any yield, making the core loop (plant → grow → harvest) impossible to complete. This is the highest-impact missing feature before EXE2 demo.

---

## User Stories

- **[P1]** As a player, I want to swipe on a fully-grown flower so that I can harvest it and clear the plot for replanting.
  Accepted when: swiping a max-stage plot removes the plant, the plot becomes empty (IsOccupied=false), and inventory receives 1x yield item.

- **[P1]** As a player, I want to see the plot return to empty soil after harvesting so that I know I can plant again.
  Accepted when: PlotView renders default empty-soil state after harvest; no ghost plant sprite remains.

- **[P1]** As a player, I want the harvest to feel instant (optimistic) so that the game doesn't freeze waiting for the server.
  Accepted when: plot clears and inventory updates immediately on swipe; background sync happens without blocking UI.

- **[P2]** As a player, I want a visual pop effect when harvesting so that the action feels satisfying.
  Accepted when: a brief scale/fade animation plays on the plant prefab before it disappears.

- **[P2]** As a player, I want to only be able to harvest max-stage plants so that early harvesting is prevented.
  Accepted when: swipe on a sub-max-stage plot in Harvest mode shows no response (no action queued).

- **[P3]** _(out of scope — yield quantity variance based on care history)_
- **[P3]** _(out of scope — "recently harvested" soil tint)_

---

## Functional Requirements

1. **FR-01:** Add `Harvest = "Harvest"` constant to `CareActionType` in `CareAction.cs`.
2. **FR-02:** `MockGardenService.SyncBatchActionsAsync()` handles HARVEST: validates `CurrentStage == maxStage`, clears `Plot.PlantedFlower`, returns 1x yield `InventoryItem` (same `FlowerTemplateId` as harvested flower) in the response.
3. **FR-03:** `InventoryManager` exposes `AddItemAsync(inventoryItem)` or equivalent for the optimistic yield grant.
4. **FR-04:** `GardenManager.OptimisticHarvest(plotId)` mirrors `OptimisticPlant` pattern: validate max stage locally → clear plot → add yield item to inventory → queue HARVEST CareAction → sync in background → rollback (re-insert plant, remove yield) on server failure.
5. **FR-05:** `InteractionManager` gains a `Harvesting` mode; `SelectHarvestTool()` switches to this mode; `SwipeInteractionHandler` routes swipes to `OptimisticHarvest` when in Harvesting mode.
6. **FR-06:** `PlotView` renders empty soil immediately on harvest (not waiting for sync). No zombie plant sprite.
7. **FR-07:** (P2) `PlotView.PlayHarvestEffect()` plays a brief scale+fade tween on the plant prefab before destroying it.

---

## Non-Functional Requirements

- Performance: Optimistic path (plot clear + inventory add) completes in < 1 frame; no async blocking on UI thread.
- Correctness: Rollback must restore both plot state AND inventory item atomically in the mock (no partial state).
- Architecture: No `UnityEngine` references in Domain layer (`CareAction.cs`, `Plot.cs`, `PlantedFlower.cs`).

---

## Success Criteria

- [ ] Plant a flower, advance to max stage (via XP cheat or natural growth), swipe in Harvest mode → plot clears in same frame, inventory gains 1x seed item.
- [ ] Swipe a non-max-stage plot in Harvest mode → nothing happens (no action, no inventory change).
- [ ] Harvest flow does not break existing OptimisticPlant flow (plant a new flower on the just-harvested plot successfully).
- [ ] (P2) A visual effect plays on harvest — no hard crash if effect assets are missing (graceful skip with log warning).

---

## Out of Scope

- Yield quantity variance (always 1x for MVP).
- "Recently harvested" soil visual state.
- Shop integration (selling harvested items) — Economy module deferred.
- Synergy bonuses on harvest yield.
- Weed/pest system.

---

## Assumptions

- `FlowerTemplate.Stages` already defines `maxStage` as the last entry in the list — harvest guard uses `CurrentStage >= Stages.Count - 1` (0-indexed) or equivalent.
- InventoryManager currently lacks `AddItemAsync`; it must be added or adapted from `UseItemAsync` reverse path.
- Swipe gesture detection already works (SwipeInteractionHandler is live); only mode routing needs extension.
- Each `FlowerTemplate` will reference a `HarvestProductId` pointing to a new `Item` of category `HarvestProduct` (e.g. `flower_sunflower` → `harvest_sunflower_bloom`). Two new ItemDataSO assets needed in MainCatalog (one per flower type).
- `ItemCategory` enum gains a `HarvestProduct` entry (alongside Seed, Consumable, Decor).
- `InventoryItem` polymorphic FK already covers `ItemId` — harvest products use this same FK (no schema change needed).

---

## Harvest Product Items (to add to catalog)

| Flower             | New HarvestProduct Item ID | Display Name (VN) | Notes                |
| ------------------ | -------------------------- | ----------------- | -------------------- |
| `flower_sunflower` | `harvest_sunflower_bloom`  | Bông Hướng Dương  | New ItemDataSO asset |
| `flower_rose`      | `harvest_rose_bloom`       | Bông Hoa Hồng     | New ItemDataSO asset |
