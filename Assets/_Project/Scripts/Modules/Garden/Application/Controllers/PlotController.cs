using UnityEngine;
using UnityEngine.EventSystems; // Add this namespace
using System.Collections.Generic;
using EcoGame.Garden.Application.Managers;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Application.Controllers
{
    /// <summary>
    /// Handles user interaction on a specific Plot object in the Scene.
    /// Communicates with InteractionManager for tool state and GardenManager for logic.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlotController : MonoBehaviour, IPointerClickHandler // Inherit IPointerClickHandler
    {
        [Tooltip("Unique ID matching the PlotState ID from the backend/mock data.")]
        [SerializeField] private string _plotId;



        // Change OnMouseDown to standard EventSystem function
        public void OnPointerClick(PointerEventData eventData)
        {
            // Check if the interaction manager and garden manager exist
            if (InteractionManager.Instance == null || GardenManager.Instance == null) return;

            // 1. Check if the player is holding a seed/planting tool
            if (InteractionManager.Instance.CurrentMode == InteractionMode.Planting)
            {
                Debug.Log($"[PlotController] Trying to plant on plot: {_plotId}");

                // Get current plot state dynamically from GardenManager (single source of truth)
                var plotState = GardenManager.Instance.GetPlotState(_plotId);
                if (plotState == null) return;

                // Ensure there is no plant on the plot before planting
                if (plotState.IsOccupied)
                {
                    Debug.LogWarning($"[PlotController] Cannot plant: Plot {_plotId} is already occupied according to server state!");
                    return;
                }

                // 2. Identify WHICH seed they are planting
                string seedToPlantId = InteractionManager.Instance.ActiveSeedId;

                if (string.IsNullOrEmpty(seedToPlantId))
                {
                    Debug.LogError("[PlotController] Cannot plant: No active seed is selected! " +
                                   "Please open your Bag UI, select a seed, and click 'Use' to equip it before clicking a plot.");
                    return;
                }

                if (EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                {
                    // Check if player has the seed in their inventory first
                    var currentInventory = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.GetCurrentInventory();
                    var inventoryItem = currentInventory.Find(item => item.ItemId == seedToPlantId);
                    int ownedQuantity = inventoryItem != null ? inventoryItem.Quantity : 0;

                    if (ownedQuantity <= 0)
                    {
                        Debug.LogError($"[PlotController] Cannot plant: No seeds left for ID '{seedToPlantId}' in inventory!");
                        InteractionManager.Instance.ResetMode();
                        return;
                    }

                    var seedData = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.GetItemData(seedToPlantId);
                    if (seedData == null)
                    {
                        Debug.LogError($"[PlotController] CRITICAL CONFIGURATION ERROR: Seed ID '{seedToPlantId}' was not found in the Item Catalog! " +
                                       "Please open your 'MainCatalog.asset' in the Unity Editor and add this seed to the 'All Items' list.");
                        return;
                    }

                    if (seedData.PlantPrefab == null)
                    {
                        Debug.LogError($"[PlotController] CRITICAL CONFIGURATION ERROR: Seed ID '{seedToPlantId}' in the Catalog has no Plant Prefab assigned! " +
                                       $"Please open the '{seedData.name}.asset' in the Unity Editor and assign a valid GameObject to its 'Plant Prefab' field.");
                        return;
                    }

                    // 3. Create the care action for planting, passing the dynamic seedToPlantId in the ActionType so the server knows what is planted
                    var plantAction = new CareAction(_plotId, "PLANT:" + seedToPlantId);

                    // 4. Send action to GardenManager - client does not instantiate or consume locally. It waits for the server response!
                    GardenManager.Instance.SyncActions(new List<CareAction> { plantAction });
                    Debug.Log($"[PlotController] Sent planting request for seed '{seedToPlantId}' on plot '{_plotId}' to server.");

                    // If we just used the last seed, reset the planting tool/mode
                    if (ownedQuantity <= 1)
                    {
                        InteractionManager.Instance.ResetMode();
                    }
                }
            }
            else
            {
                Debug.Log($"[PlotController] Clicked on plot {_plotId} with no tool selected.");
            }
        }
    }
}
