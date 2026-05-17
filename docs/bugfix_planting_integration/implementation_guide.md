# Bug Fix Plan: Planting & Inventory Integration
This document details the gap analysis, root cause, and implementation plan to resolve the issue where plots fail to grow flowers in the newly refactored inventory integration code.

## 🔍 Root Cause Analysis (Phân Tích Nguyên Nguyên Gốc Rễ)

By comparing the working code (commit `383ff3e`) and the new inventory-integrated code (commit `7061140`), we identified two major issues that combined to cause the bug:

### 1. The Direct Click Fallback Gap (`ActiveSeedId` is Null)
*   **Original Flow:** The player clicked the screen button `Grow_Icon_UI` directly. This set `InteractionManager.Instance.CurrentMode = InteractionMode.Planting`, but kept `ActiveSeedId = null`.
*   **Original Code:** `PlotController` bypassed inventory data entirely and directly instantiated `_flowerPrefab` (which was hardcoded in `Plot.prefab` to refer to the green seed's plant prefab).
*   **New Code:** `PlotController` tries to resolve `ActiveSeedId` from the inventory catalog to fetch the specific plant prefab (`seedData.PlantPrefab`). If `ActiveSeedId` is null, it falls back to `_flowerPrefab`.
*   **The Bug:** Because the serialized `_flowerPrefab` reference was removed from `Plot.prefab` in the refactor (to enforce dynamic catalog lookup), `_flowerPrefab` in the Inspector is `None`. Therefore, clicking `Grow_Icon_UI` directly results in a null prefab, and **nothing gets planted.**

### 2. No Fallback Rule Compliance
*   Absolutely no hardcoded string IDs (like `"seed_1"`) or assets are written in production C# logic to bypass configuration errors. Everything must be resolved strictly from the catalog/equipped item, or fall back to the Inspector configuration, prompting the developer if the configuration is missing.

---

## 🛠️ Proposed Solution (Giải Pháp Đề Xuất)

We modified `PlotController.cs` to handle planting strictly without hardcoded logic:

```mermaid
graph TD
    A[Player clicks Plot in Planting Mode] --> B{Is ActiveSeedId set?}
    B -->|Yes| C[Check Inventory Quantity]
    C -->|Quantity <= 0| D[LogError & Block Planting]
    C -->|Quantity > 0| E[Get Seed Prefab from Catalog]
    B -->|No| F{Is Inspector _flowerPrefab assigned?}
    E --> G[Instantiate Prefab]
    F -->|Yes| G
    F -->|No| H[LogError with Configuration Steps & Block]
    G --> I{Was seed equipped?}
    I -->|Yes| J[Consume 1 seed from Inventory via UseItem]
    I -->|No| K[Sandbox Mode: No consumption]
```

### Decoupled Code Logic:
1.  **Inventory Check:** Validate if `ActiveSeedId` is assigned and if the quantity is greater than 0 before spawning.
2.  **Visual Prefab:** If a seed is equipped, use its catalog `PlantPrefab`. Otherwise, fall back to the Inspector `_flowerPrefab`.
3.  **Strict Configuration:** If both are missing, log a clear `LogError` with Editor configuration instructions instead of silently failing or hardcoding default IDs.

---

## 📝 Unity Configuration Instructions (Hướng Dẫn Cấu Hình Unity Editor)

To ensure the game works properly without any hardcoded values, please follow these steps to configure your Unity Scene & Prefabs:

### 1. Configure the Plot Prefab (Cấu hình Ô Đất Mặc Định)
If you want to support clicking the `Grow_Icon_UI` directly on the screen without opening the Bag (Sandbox Mode), you need to assign a fallback prefab in the Plot Inspector:
1.  In the Project window, navigate to `Assets/_Project/Prefabs/Plot/Plot.prefab` (or open it via the hierarchy).
2.  Select the **Plot** root GameObject.
3.  Locate the **Plot Controller** component in the Inspector.
4.  Find the field **Flower Prefab** (`_flowerPrefab`).
5.  Drag and drop the **Plant_Green_Prefab** (from `Assets/_Project/Prefabs/Plants/`) or your default flower prefab into this field.
6.  Save/Apply the Prefab changes.

### 2. Register Prefabs in the ScriptableObject Catalog (Cấu hình Hạt Giống Trong Catalog)
To make dynamic seed selection work when using seeds from the Bag:
1.  Navigate to `Assets/_Project/Scripts/Data/Seed_Green_Data.asset` and `Assets/_Project/Scripts/Data/Seed_Blue_Data.asset`.
2.  Verify that each has the correct **Id** (`seed_1` for Green Tea, `seed_2` for Blue Seed).
3.  Ensure the **Plant Prefab** field is correctly assigned to the visual plant prefab (e.g. `Plant_Green_Prefab` for Green seed and `Plant_Blue_Prefab` for Blue seed).
4.  Navigate to `Assets/_Project/Scripts/Data/MainCatalog.asset`.
5.  Ensure both seed ScriptableObjects are registered in the **All Items** list.
