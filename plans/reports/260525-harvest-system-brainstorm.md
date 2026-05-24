# Brainstorm: Harvest System

**Date:** 2026-05-25

---

## Ideas Explored

**A. Harvest as one-shot care action (recommended)**
Player swipes on a max-stage plant → triggers HARVEST CareAction → MockGardenService validates stage + clears plot → yield item added to inventory. Mirrors existing OptimisticPlant pattern exactly.

**B. Tap-to-harvest (separate interaction mode)**
A dedicated "harvest mode" button, like planting. More explicit UX but adds yet another mode to InteractionManager; over-engineered for a single action type.

**C. Auto-harvest on max stage**
Plant auto-harvests when XP hits max. Simpler but kills player agency and removes the satisfying "harvest moment". Rejected.

**D. Harvest with yield variance (quantity/quality)**
Roll yield amount based on care history (watered/fertilized). Good long-term design but premature for EXE2 demo; defer to after care actions are complete.

**E. Continue water/fertilize care plan first**
The plan exists (phases 2-5 TODO). Domain is ready (LastWateredAt/LastFertilizedAt on PlantedFlower). But without harvest, even fully-grown plants are stuck. Harvest first makes the loop demoable now.

---

## User's Direction

User chose "Gameplay vườn" as the broad direction. No specific feature named — decision delegated to Claude after full codebase audit.

**Claude's read:** The most impactful single change is Harvest. Plant → grow → harvest forms the minimum demoable loop. Water/fertilize (existing plan) can cook immediately after.

---

## Open Questions

1. **Yield item type** — Does harvesting a Sunflower give back `flower_sunflower` seed or a new "Sunflower bloom" item? For MVP: return 1x corresponding FlowerTemplate seed (simplest, reuses existing inventory types).
2. **Harvest condition** — Harvest only when `CurrentStage == maxStage`? Or any time after planting? For MVP: max stage only.
3. **Plot state after harvest** — Plot becomes empty (IsOccupied=false, PlantedFlower=null). Should soil retain "recently harvested" state for any visual? For MVP: just clear to default soil.

---

## Risks

1. **OptimisticHarvest rollback** — If server rejects, we need to re-insert the PlantedFlower AND deduct the returned yield item. The rollback path is slightly more complex than OptimisticPlant's rollback. Mitigation: implement rollback before UI.
2. **CareActionType constants** — `HARVEST` not yet defined in `CareAction.cs`. Simple addition but must be consistent with what MockGardenService expects.
3. **Inventory AddItem** — InventoryManager likely has `UseItemAsync` but may not have `AddItemAsync` (reverse direction). Need to audit before Phase 2.
