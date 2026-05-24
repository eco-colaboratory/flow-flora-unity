using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of a garden plot. Refreshes from a Plot snapshot.
    /// </summary>
    public class PlotView : MonoBehaviour
    {
        [Header("Identification")]
        [SerializeField] private string _plotId;

        [Header("Visual Elements")]
        [SerializeField] private Renderer _soilRenderer;
        [SerializeField] private Color _dryColor = Color.grey;
        [SerializeField] private Color _wetColor = new Color(0.4f, 0.2f, 0.1f);

        public string PlotId => _plotId;

        private GameObject _currentPlantInstance;

        public void Refresh(Plot plot)
        {
            if (plot == null)
            {
                Debug.LogWarning($"[PlotView] Refresh called with null Plot on '{gameObject.name}'.");
                return;
            }

            if (_soilRenderer != null)
            {
                bool isWet = (System.DateTime.UtcNow - (plot.CurrentPlant?.LastWateredAt ?? System.DateTime.MinValue)).TotalMinutes < 30;
                _soilRenderer.material.color = isWet ? _wetColor : _dryColor;
            }

            if (plot.IsOccupied && plot.CurrentPlant != null)
            {
                var flowerTemplateId = plot.CurrentPlant.FlowerTemplateId;
                GameObject prefabToGrow = null;

                if (EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                {
                    var seedData = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.GetItemData(flowerTemplateId);
                    if (seedData != null) prefabToGrow = seedData.PlantPrefab;
                    else Debug.LogError($"[PlotView] No ItemDataSO in catalog for FlowerTemplate '{flowerTemplateId}'.");
                }
                else
                {
                    Debug.LogError("[PlotView] InventoryManager.Instance is null. Cannot resolve plant prefab.");
                }

                if (prefabToGrow != null && _currentPlantInstance == null)
                {
                    _currentPlantInstance = Instantiate(prefabToGrow, transform.position, Quaternion.identity, transform);
                }
                else if (prefabToGrow == null)
                {
                    Debug.LogError($"[PlotView] Plant prefab missing for FlowerTemplate '{flowerTemplateId}'.");
                }

                // Drive the EXP bar / level HUD on the spawned plant.
                if (_currentPlantInstance != null && prefabToGrow != null)
                {
                    var plantView = _currentPlantInstance.GetComponent<PlantView>()
                                    ?? _currentPlantInstance.GetComponentInChildren<PlantView>(true);
                    if (plantView != null)
                    {
                        EcoGame.Garden.Domain.Entities.FlowerTemplate template = null;
                        if (EcoGame.Garden.Application.Managers.GardenManager.Instance != null)
                            template = EcoGame.Garden.Application.Managers.GardenManager.Instance.GetFlowerTemplate(flowerTemplateId);

                        plantView.UpdateVisuals(plot.CurrentPlant, prefabToGrow, template);
                    }
                }
            }
            else if (_currentPlantInstance != null)
            {
                Destroy(_currentPlantInstance);
                _currentPlantInstance = null;
            }
        }

        public void PlayCareEffect(string actionType)
        {
            Debug.Log($"[PlotView] Playing {actionType} effect on plot {_plotId}");
        }
    }
}
