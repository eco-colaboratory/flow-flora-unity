# Flow Flora - Project Memory

Last Updated: 2026-05-17T14:25:00+07:00
Current State: Active Development

---

## 1. Project Overview & Architectural Standards
* **Game Name:** Flow & Flora (2D Mobile Portrait virtual gardening + focus mode + cultural connections).
* **Architecture:** Strictly **Clean Architecture** (4-layered separation):
  * **Domain:** Entities, interfaces, and pure C# business logic (e.g., `PlotState`, `PlantState`, `InventoryItem`).
  * **Application:** Use cases that orchestrate logic (e.g., `UseItemUseCase`, `SyncBatchActionsUseCase`) and managers/controllers (`InventoryManager`, `GardenManager`, `InteractionManager`).
  * **Infrastructure/Data:** Implementations of domain interfaces (e.g., `MockInventoryService`, `MockGardenService`) and Unity `ScriptableObject` configurations (`ItemCatalogSO`, `ItemDataSO`).
  * **Presentation:** UI Controllers query elements (e.g., `InventoryView` using UI Toolkit) and Unity Views (`PlotView`, `PlantView`, `PlotController`).
* **Design Patterns:** Model-View-Presenter (MVP) for UI, Singleton sparingly for global managers (`InventoryManager`, `GardenManager`, `InteractionManager`), and Event-Driven architecture using C# actions.

---

## 2. Core Modules & Subsystems Status

### A. Inventory System (Túi đồ)
* **Status:** Core Architecture Completed.
* **Key Files:**
  * Domain: [InventoryItem.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/InventoryItem.cs), [ItemDefinition.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Entities/ItemDefinition.cs), [IInventoryService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Domain/Interfaces/IInventoryService.cs)
  * Application: [UseItemUseCase.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Application/UseCases/UseItemUseCase.cs), [InventoryManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Application/Managers/InventoryManager.cs)
  * Infrastructure: [MockInventoryService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Services/MockInventoryService.cs), [ItemDataSO.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Data/ItemDataSO.cs), [ItemCatalogSO.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Infrastructure/Data/ItemCatalogSO.cs)
  * Presentation: [InventoryView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Inventory/Presentation/Views/InventoryView.cs) (using UI Toolkit + USS).
* **Current State:** Successfully loaded and displays mock seeds (`seed_1` and `seed_2`). Ready for full integration with planting interaction.

### B. Garden System (Hệ thống Vườn)
* **Status:** Core Implementation Completed.
* **Key Files:**
  * Domain: [PlotState.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/PlotState.cs), [PlantState.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/PlantState.cs), [PlantDefinition.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/PlantDefinition.cs), [CareAction.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Entities/CareAction.cs), [IGardenService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Domain/Services/IGardenService.cs)
  * Application: [GardenManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Managers/GardenManager.cs), [InteractionManager.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Managers/InteractionManager.cs), [PlotController.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Application/Controllers/PlotController.cs)
  * Infrastructure: [MockGardenService.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Infrastructure/Services_MockData/MockGardenService.cs) (pre-plants a flower at index 0).
  * Presentation: [PlotView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlotView.cs), [PlantView.cs](file:///d:/DOCUMENTFPT/SEMESTER_8/EXE2/flow-flora-unity/Assets/_Project/Scripts/Modules/Garden/Presentation/Views/PlantView.cs)
* **Current State:** Supports click-to-plant using the current selected seed from `InteractionManager`. Communicates with inventory to deduct used seeds.

### C. Player Movement (Di chuyển người chơi)
* **Status:** Pending / In Progress. (SUBFOLDER `docs/playerMovement` exists with planning files).

---

## 3. Technology Preferences & Custom Rules
* **UI Framework:** **UI Toolkit** (UXML & USS) exclusively for 2D interface layouts (e.g., bag/inventory popups).
* **Input System:** Unity **New Input System** (`UnityEngine.InputSystem`) for modern input handling. Legacy `UnityEngine.Input` is strictly forbidden.
* **Component Caching:** Perform all `GetComponent` operations inside `Awake` or `Start` and cache variables. Never query in `Update`.
* **String Tag Comparison:** Always use `CompareTag()` instead of direct equality `tag ==`.
* **Comments & Language Policies:**
  * Script documentation and comments must be written in **English**.
  * Feature planning guidelines (`docs/{feature_name}/implementation_guide.md`) must be written in both English and **Vietnamese** for clear collaboration with the developer.
