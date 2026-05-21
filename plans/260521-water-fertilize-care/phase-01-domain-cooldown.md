# Phase 1: Domain & Cooldown Rules

## Requirements

Establish the domain data model that tracks when each care action was last performed on a plant, define the per-action cooldown durations in `PlantDefinition`, and make `MockGardenService` enforce those cooldowns as a simulated authoritative server check. After this phase, the domain layer accurately represents whether a plant can currently be watered or fertilized, and the mock service rejects actions that violate cooldown rules.

## Steps

1. Confirm `PlantState` already exposes `LastWateredAt` and `LastFertilizedAt`; treat `DateTime.MinValue` as “never cared” (no schema change unless server persistence requires nullable types later).
2. Confirm `PlantDefinition` already exposes watering/fertilizing XP and cooldown seconds; align ScriptableObject assets in the Editor with design values (e.g. 10800s water).
3. Introduce an injectable `ITimeProvider` (UTC `Now`) in Domain; use it in guard logic and `MockGardenService` so cooldown checks cannot diverge via ad-hoc `DateTime.Now` calls.
4. Implement pure `CanWater` and `CanFertilize` guard methods (domain service or static helpers) that take `PlantState`, `PlantDefinition`, and `ITimeProvider`; no Unity dependencies.
5. Update `MockGardenService` to load/use `PlantDefinition` per plant when validating each `WATER`/`FERTILIZE` action; reject with per-action failure (not exception) when cooldown not elapsed.
6. Ensure `MockGardenService` validates each `CareAction` in a batch independently, recording per-action success or failure, so partial batches are handled correctly.
7. Write unit-testable domain logic for the guard methods with a fake `ITimeProvider`; cover: never cared (`MinValue`), exactly at cooldown expiry, one second before expiry (denied).

## Success Criteria

- A `PlantState` with a null last-watered timestamp passes `CanWater` regardless of `PlantDefinition` cooldown value.
- A `PlantState` whose last-watered timestamp is within the cooldown window returns `false` from `CanWater`.
- A `PlantState` whose last-watered timestamp is at or past the cooldown window returns `true` from `CanWater`.
- `MockGardenService` returns a failure result (not an exception) when a `WATER` action is submitted for a plant that is still within its cooldown.
- `MockGardenService` returns success when the same action is submitted after the cooldown has elapsed.
- All guard logic compiles without errors and is reachable from both Application and Infrastructure layers.

## Risks

- Schema change to `PlantState` may require updating all construction sites in test fixtures and the mock data setup; audit these before starting the edit.
- Cooldown seconds stored in `PlantDefinition` ScriptableObject assets must be set to meaningful test values (e.g. 10800 seconds = 3 hours) in the Unity Editor after this phase; document the required asset configuration step.
