# Flow Flora - Project Memory

Last Updated: 2026-05-24
Current State: Active Development — Schema Aligned with Backend

---

## 1. Project Overview & Architectural Standards
* **Game Name:** Flow & Flora (2D Mobile Portrait virtual gardening + focus mode + cultural connections).
* **Architecture:** Strictly **Clean Architecture** (4-layered separation):
  * **Domain:** Entities, interfaces, pure C# business logic (`Plot`, `PlantedFlower`, `FlowerTemplate`, `Synergy`, `CareAction`, `UserInventory`, `InventoryItem`, `Item`, `Decor`, `User`).
  * **Application:** Use cases (`GetGardenStateUseCase`, `SyncBatchActionsUseCase`, `UseItemUseCase`) and managers/controllers (`InventoryManager`, `GardenManager`, `InteractionManager`, `PlotController`).
  * **Infrastructure/Data:** Implementations of domain interfaces (`MockInventoryService`, `MockGardenService`) and Unity `ScriptableObject` configurations (`ItemCatalogSO`, `ItemDataSO`, `FlowerTemplateSO`).
  * **Presentation:** UI Toolkit views (`InventoryView`) and Unity Views (`PlotView`, `PlantView`).
* **Design Patterns:** Model-View-Presenter (MVP) for UI, Singleton sparingly for global managers (`InventoryManager`, `GardenManager`, `InteractionManager`), Event-Driven architecture using C# actions.

---

## 2. Database Schema Alignment (2026-05-24)

The Domain layer now mirrors the backend DB tables wire-shape-compatible (no separate DTO/mapper layer for this stage):

| Backend Table        | Client Domain Entity           | Notes                                              |
|----------------------|--------------------------------|----------------------------------------------------|
| `User`               | `User`                         | Player account (stub).                             |
| `Synergy`            | `Synergy`                      | Buff group (XP+, cooldown−).                       |
| `FlowerTemplate`     | `FlowerTemplate`               | Replaces legacy `PlantDefinition`. XP / cooldown moved to `Item`. |
| `UserGarden`         | `UserGarden`                   | One garden per user; holds Plots.                  |
| `Plot`               | `Plot`                         | Replaces legacy `PlotState`. Embeds `PlantedFlower`. |
| `PlantedFlower`      | `PlantedFlower`                | Replaces legacy `PlantState`. Promoted to top-level entity. |
| `Item`               | `Item`                         | Consumables only (Water / Fertilizer / Pesticide). |
| `Decor`              | `Decor`                        | Decorative items (stub).                           |
| `UserInventory`      | `UserInventory`                | Container; one per user.                           |
| `InventoryItem`      | `InventoryItem` (polymorphic)  | Holds one of `FlowerTemplateId` / `ItemId` / `DecorId` per row; `Category` is the discriminator. |

**CareAction migrated:** `ItemId` → `ReferenceId`. Semantic: PLANT → `FlowerTemplate.Id`; WATER/FERTILIZE/PESTICIDE → `Item.Id`. `CareActionType` is now a static class of string constants (`Plant`, `Water`, `Fertilize`, `Pesticide`).

**ScriptableObject migration:** `PlantDataSO` → `FlowerTemplateSO` (new file). `ItemDataSO` rewritten polymorphic (class name preserved → `.asset` GUIDs survive) — single asset can describe a Seed, Consumable, or Decor entry.

---

## 3. Core Modules & Subsystems Status

### A. Inventory System (Túi đồ)
* **Status:** Schema-aligned with backend.
* **Key Files:**
  * Domain: [InventoryItem.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/InventoryItem.cs), [UserInventory.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/UserInventory.cs), [Item.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/Item.cs), [Decor.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/Decor.cs), [IInventoryService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Interfaces/IInventoryService.cs)
  * Application: [UseItemUseCase.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Application/UseCases/UseItemUseCase.cs), [InventoryManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Application/Managers/InventoryManager.cs)
  * Infrastructure: [MockInventoryService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Services/MockInventoryService.cs), [ItemDataSO.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Data/ItemDataSO.cs), [ItemCatalogSO.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Data/ItemCatalogSO.cs)
  * Presentation: [InventoryView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Presentation/Views/InventoryView.cs), [InventoryPresenter.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Presentation/Presenters/InventoryPresenter.cs)
* **Current State:** Polymorphic `InventoryItem` (Seed / Consumable / Decor). Seeds are keyed by `FlowerTemplate.Id` (matches mock `flower_sunflower` / `flower_rose`). All public identifiers exposed by InventoryManager / InventoryView are per-user `InventoryItem.Id` (not the reference id).

### B. Garden System (Hệ thống Vườn)
* **Status:** Schema-aligned with backend. Optimistic UI preserved.
* **Key Files:**
  * Domain: [Plot.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/Plot.cs), [PlantedFlower.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/PlantedFlower.cs), [FlowerTemplate.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/FlowerTemplate.cs), [Synergy.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/Synergy.cs), [UserGarden.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/UserGarden.cs), [CareAction.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/CareAction.cs), [IGardenService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Services/IGardenService.cs)
  * Application: [GardenManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Managers/GardenManager.cs), [InteractionManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Managers/InteractionManager.cs), [PlotController.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Controllers/PlotController.cs), [GetGardenStateUseCase.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/UseCases/GetGardenStateUseCase.cs), [SyncBatchActionsUseCase.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/UseCases/SyncBatchActionsUseCase.cs)
  * Infrastructure: [MockGardenService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Infrastructure/Services_MockData/MockGardenService.cs), [FlowerTemplateSO.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Infrastructure/Data/FlowerTemplateSO.cs)
  * Presentation: [PlotView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlotView.cs), [PlantView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlantView.cs), [GardenPresenter.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Presenters/GardenPresenter.cs), [SwipeInteractionHandler.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Interaction/SwipeInteractionHandler.cs)
* **Current State:** Server-authoritative + Optimistic UI. `GardenManager.OptimisticPlant(plotId, flowerTemplateId)` plants locally then dispatches a background `CareAction(PLANT, flowerTemplateId)`. Rollback re-clears the plot and refunds the inventory entry on failure.

### C. Player Movement (Di chuyển người chơi)
* **Status:** Pending / In Progress.

---

## 4. Technology Preferences & Custom Rules
* **UI Framework:** **UI Toolkit** (UXML & USS) exclusively for 2D interface layouts.
* **Input System:** Unity **New Input System** (`UnityEngine.InputSystem`). Legacy `UnityEngine.Input` is strictly forbidden.
* **Component Caching:** All `GetComponent` calls inside `Awake` or `Start`; cache the result. Never query in `Update`.
* **String Tag Comparison:** Always use `CompareTag()` instead of `tag ==`.
* **No Fallback/Mock Code in Production:** Production C# must never paper over missing Unity Editor configuration with hardcoded IDs or default prefabs. If config is missing, log an explicit error pointing to the asset that must be fixed.
* **Comments & Language Policies:**
  * Script documentation and comments must be written in **English**.
  * Feature planning guidelines (`docs/{feature_name}/implementation_guide.md`) must be written in both English and **Vietnamese**.
* **Domain layer:** No `UnityEngine` references inside the Domain layer.
