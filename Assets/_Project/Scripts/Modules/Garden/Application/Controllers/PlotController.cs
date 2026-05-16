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

        [Header("Visuals")]
        [Tooltip("Prefab of the tree/flower that will grow when planted")]
        [SerializeField] private GameObject _flowerPrefab;

        // Variable to store the flower currently growing on this plot
        private GameObject _currentPlant;

        // Change OnMouseDown to standard EventSystem function
        public void OnPointerClick(PointerEventData eventData)
        {
            // Check if the interaction manager exists
            if (InteractionManager.Instance == null) return;

            // 1. Check if the player is holding a seed/planting tool
            if (InteractionManager.Instance.CurrentMode == InteractionMode.Planting)
            {
                Debug.Log($"[PlotController] Trying to plant on plot: {_plotId}");

                // Ensure there is no plant on the plot before planting
                if (_currentPlant != null)
                {
                    Debug.Log("This plot already has a plant!");
                    return;
                }

                // 2. Identify WHICH seed they are planting
                string seedToPlantId = InteractionManager.Instance.ActiveSeedId;
                GameObject prefabToGrow = _flowerPrefab; // Default fallback

                if (!string.IsNullOrEmpty(seedToPlantId) && EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                {
                    var seedData = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.GetItemData(seedToPlantId);
                    if (seedData != null)
                    {
                        if (seedData.PlantPrefab != null)
                        {
                            prefabToGrow = seedData.PlantPrefab;
                        }
                        else
                        {
                            Debug.LogWarning($"[PlotController] Seed '{seedToPlantId}' found in catalog but has no Plant Prefab assigned!");
                        }
                    }
                }

                // 3. Create the care action for planting
                var plantAction = new CareAction(_plotId, "PLANT");

                // 4. Send action to GardenManager
                if (GardenManager.Instance != null)
                {
                    GardenManager.Instance.SyncActions(new List<CareAction> { plantAction });
                }

                // --- FLOWER DISPLAY CODE ---
                if (prefabToGrow != null)
                {
                    // Create a flower at the center position of the plot (transform.position)
                    _currentPlant = Instantiate(prefabToGrow, transform.position, Quaternion.identity);
                    
                    // Assign the flower as a child of this Plot to keep the Hierarchy structure clean
                    _currentPlant.transform.SetParent(this.transform);
                    
                    Debug.Log($"[PlotController] Successfully planted {prefabToGrow.name}");

                    // Consume the seed from Inventory
                    if (!string.IsNullOrEmpty(seedToPlantId) && EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                    {
                        // Fire and forget warning ignoring, or async
                        _ = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.UseItem(seedToPlantId, 1);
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
