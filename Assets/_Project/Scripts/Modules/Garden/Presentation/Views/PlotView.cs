using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of a garden plot.
    /// Handles visual states like empty, occupied, dry, or wet soil.
    /// </summary>
    public class PlotView : MonoBehaviour
    {
        [Header("Identification")]
        [SerializeField] private string _plotId; // Unique ID from the database
        
        [Header("Visual Elements")]
        [SerializeField] private Renderer _soilRenderer;
        [SerializeField] private Color _dryColor = Color.grey;
        [SerializeField] private Color _wetColor = new Color(0.4f, 0.2f, 0.1f); // Dark brown

        public string PlotId => _plotId;

        private GameObject _currentPlantInstance;

        /// <summary>
        /// Updates the visual state based on plot data.
        /// </summary>
        public void Refresh(PlotState state)
        {
            if (state == null)
            {
                Debug.LogWarning($"[PlotView] Refresh called with null state on GameObject '{gameObject.name}'!");
                return;
            }

            Debug.Log($"[PlotView] Refreshing plot '{_plotId}' (GameObject: '{gameObject.name}'). State occupied: {state.IsOccupied}, Plant ID: {(state.CurrentPlant != null ? state.CurrentPlant.PlantId : "null")}");

            // Update soil color based on last watered time (simplified)
            if (_soilRenderer != null)
            {
                bool isWet = (System.DateTime.Now - (state.CurrentPlant?.LastWateredAt ?? System.DateTime.MinValue)).TotalMinutes < 30;
                _soilRenderer.material.color = isWet ? _wetColor : _dryColor;
                Debug.Log($"[PlotView] Soil color updated for plot '{_plotId}' (Wet: {isWet})");
            }
            else
            {
                Debug.LogWarning($"[PlotView] WARNING: _soilRenderer is null on plot '{_plotId}'!");
            }

            // Manage the PlantView child component dynamically based on the state
            if (state.IsOccupied && state.CurrentPlant != null)
            {
                string lookupId = state.CurrentPlant.PlantId;
                Debug.Log($"[PlotView] Plot '{_plotId}' is occupied by plant '{lookupId}'. Mapping and resolving prefab...");
                
                if (lookupId == "sunflower_01") lookupId = "seed_1";
                if (lookupId == "rose_01") lookupId = "seed_2";

                GameObject prefabToGrow = null;
                if (EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                {
                    var seedData = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.GetItemData(lookupId);
                    if (seedData != null)
                    {
                        prefabToGrow = seedData.PlantPrefab;
                        Debug.Log($"[PlotView] Resolved plant prefab '{prefabToGrow?.name}' from Catalog using ID '{lookupId}'");
                    }
                    else
                    {
                        Debug.LogError($"[PlotView] ERROR: Failed to find ItemData in catalog for ID '{lookupId}'!");
                    }
                }
                else
                {
                    Debug.LogError("[PlotView] ERROR: InventoryManager.Instance is null! Cannot fetch catalog data.");
                }

                if (prefabToGrow != null)
                {
                    if (_currentPlantInstance == null)
                    {
                        _currentPlantInstance = Instantiate(prefabToGrow, transform.position, Quaternion.identity);
                        _currentPlantInstance.transform.SetParent(this.transform);
                        Debug.Log($"[PlotView] Spawned visual plant '{prefabToGrow.name}' for type '{state.CurrentPlant.PlantId}' on plot '{state.Id}'");
                    }
                    else
                    {
                        Debug.Log($"[PlotView] Plant visual for plot '{state.Id}' is already spawned: '{_currentPlantInstance.name}'");
                    }
                }
                else
                {
                    Debug.LogError($"[PlotView] CRITICAL: Cannot spawn plant visual because prefab for ID '{state.CurrentPlant.PlantId}' (mapped to '{lookupId}') was resolved as null!");
                }
            }
            else
            {
                // If plot is empty, make sure to clean up the visual instance
                if (_currentPlantInstance != null)
                {
                    Destroy(_currentPlantInstance);
                    _currentPlantInstance = null;
                    Debug.Log($"[PlotView] Cleared visual plant on plot '{state.Id}' because it is empty.");
                }
            }
        }

        public void PlayCareEffect(string actionType)
        {
            Debug.Log($"[PlotView] Playing {actionType} effect on plot {_plotId}");
            // TODO: Play particles or animations
        }
    }
}
