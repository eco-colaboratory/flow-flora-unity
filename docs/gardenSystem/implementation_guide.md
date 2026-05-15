# Implementation Guide: Garden & Planting System (Refined)

## 1. Overview
This system handles the core gameplay loop where players plant, grow, and care for flowers. It uses a **Clean Architecture** (4 layers) to ensure security, maintainability, and scalability.

## 2. Architectural Decisions
- **Clean Architecture:** Separation into Domain, Application, Infrastructure, and Presentation layers.
- **Server-Authoritative:** All XP calculations and cooldown validations are performed on the server.
- **Local Prediction & Reconciliation:** UI responds immediately to user input, then synchronizes with the server and rolls back if necessary.
- **Batch Syncing:** Swipe actions are queued and sent to the server in a single request to optimize network usage.
- **Data-Driven & Metadata Sync:** Master data (plant configs) is synced from the server at game startup.

## 3. Class Structure (Actual Implementation)

### A. Domain Layer (`Garden/Domain/`)
*Pure C# logic and entities, independent of Unity.*
- **`PlantState`:** Entity for dynamic plant data (XP, Stage, Cooldowns).
- **`PlotState`:** Entity for garden plot status.
- **`PlantDefinition`:** Master data model for plant species.
- **`IGardenService`:** Interface for data operations (GetGarden, SavePlot, SyncBatch).

### B. Application Layer (`Garden/Application/`)
*Orchestrates Domain and Infrastructure layers.*
- **`GardenManager` (In Progress):** The central orchestrator that manages plot states and communicates with the service.
- **Use Cases:** Specific logic for Planting and Care actions.

### C. Infrastructure Layer (`Garden/Infrastructure/`)
*Technical implementations of Domain interfaces.*
- **`MockGardenService`:** Provides simulated data and delay for development without a server.
- **`APIGardenService` (Future):** Real implementation for Web Admin integration.

### D. Presentation Layer (`Garden/Presentation/`)
*Unity-specific components and UI.*
- **`SwipeInteractionHandler`:** Uses **New Input System** to detect swipes and queue actions.
- **`PlantDataSO`:** ScriptableObject wrapper for configuring plant data in the Inspector.
- **`PlotView` / `PlantView` (Upcoming):** Visual representation of the garden.

## 4. Logic Flow (Optimized)

### Care Action Sync
1. **Input:** `SwipeInteractionHandler` detects a swipe across a plot.
2. **Prediction:** Local UI immediately shows care effects (e.g., watering bubbles).
3. **Queueing:** Action is added to an internal `ActionQueue`.
4. **Syncing:** After swipe ends or every 2s, `GardenManager` sends a batch request via `IGardenService.SyncBatchActionsAsync`.
5. **Reconciliation:** If server response differs from local state, the UI is corrected.

## 5. Implementation Roadmap

1. **[DONE] Phase 1: Domain & Data Structure** - Created Entities, Definitions, and Mock Service.
2. **[DONE] Phase 2: Interaction Foundation** - Implemented Refactored `SwipeInteractionHandler` with New Input System.
3. **[IN PROGRESS] Phase 3: Application Logic** - Implementing `GardenManager` and Use Cases.
4. **[TODO] Phase 4: Visuals & Views** - Creating `PlotView` and `PlantView` components.
5. **[TODO] Phase 5: API Integration** - Switching from Mock to Real API once Web Admin is ready.

---
**Status:** In Progress (Phase 3).
**Language Rule:** All code comments and logs must be in English.
