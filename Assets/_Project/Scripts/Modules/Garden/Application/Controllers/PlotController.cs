using UnityEngine;
using UnityEngine.EventSystems;
using EcoGame.Garden.Application.Managers;

namespace EcoGame.Garden.Application.Controllers
{
    /// <summary>
    /// Handles user clicks on a Plot GameObject. Routes the planting intent into
    /// GardenManager.OptimisticPlant. Pure UI-side controller — no business logic.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlotController : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("Unique ID matching the Plot.Id from the backend/mock data.")]
        [SerializeField] private string _plotId;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (InteractionManager.Instance == null || GardenManager.Instance == null) return;
            if (InteractionManager.Instance.CurrentMode != InteractionMode.Planting)
            {
                Debug.Log($"[PlotController] Clicked on plot {_plotId} with no tool selected.");
                return;
            }

            var plot = GardenManager.Instance.GetPlot(_plotId);
            if (plot == null) return;

            if (plot.IsOccupied)
            {
                Debug.LogWarning($"[PlotController] Plot {_plotId} is already occupied.");
                return;
            }

            string flowerTemplateId = InteractionManager.Instance.ActiveSeedId;
            if (string.IsNullOrEmpty(flowerTemplateId))
            {
                Debug.LogError("[PlotController] No active seed selected. Open the Bag UI, select a seed, click 'Use' to equip it.");
                return;
            }

            var inv = EcoGame.Inventory.Application.Managers.InventoryManager.Instance;
            if (inv == null)
            {
                Debug.LogError("[PlotController] InventoryManager.Instance is null. Cannot validate seed availability.");
                return;
            }

            var seedEntry = inv.FindEntryByReferenceId(flowerTemplateId);
            int owned = seedEntry != null ? seedEntry.Quantity : 0;
            if (owned <= 0)
            {
                Debug.LogError($"[PlotController] No seeds left in inventory for '{flowerTemplateId}'.");
                InteractionManager.Instance.ResetMode();
                return;
            }

            var seedData = inv.GetItemData(flowerTemplateId);
            if (seedData == null)
            {
                Debug.LogError($"[PlotController] CONFIG ERROR: '{flowerTemplateId}' not found in Item Catalog. Add it to MainCatalog.AllItems.");
                return;
            }
            if (seedData.PlantPrefab == null)
            {
                Debug.LogError($"[PlotController] CONFIG ERROR: '{seedData.name}' has no Plant Prefab assigned.");
                return;
            }

            GardenManager.Instance.OptimisticPlant(_plotId, flowerTemplateId);

            if (owned <= 1) InteractionManager.Instance.ResetMode();
        }
    }
}
