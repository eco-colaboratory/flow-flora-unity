using UnityEngine;
using UnityEngine.EventSystems;
using EcoGame.Garden.Application.Managers;
using EcoGame.Inventory.Application.Managers;

namespace EcoGame.Garden.Application.Controllers
{
    /// <summary>
    /// Handles user clicks on a Plot GameObject. Routes the intent to GardenManager:
    /// - Planting mode + empty plot       → OptimisticPlant
    /// - UsingConsumable mode + occupied  → OptimisticUseConsumable
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class PlotController : MonoBehaviour, IPointerClickHandler
    {
        [Tooltip("Unique ID matching the Plot.Id from the backend/mock data.")]
        [SerializeField] private string _plotId;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (InteractionManager.Instance == null || GardenManager.Instance == null) return;

            switch (InteractionManager.Instance.CurrentMode)
            {
                case InteractionMode.Planting:
                    HandlePlanting();
                    break;
                case InteractionMode.UsingConsumable:
                    HandleConsumable();
                    break;
                case InteractionMode.Harvesting:
                    HandleHarvesting();
                    break;
                default:
                    Debug.Log($"[PlotController] Clicked on plot {_plotId} with no tool equipped.");
                    break;
            }
        }

        private void HandlePlanting()
        {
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
                Debug.LogError("[PlotController] No active seed equipped. Open the Bag UI, select a seed, click 'Use' to equip it.");
                return;
            }

            var inv = InventoryManager.Instance;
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

        private void HandleHarvesting()
        {
            var plot = GardenManager.Instance.GetPlot(_plotId);
            if (plot == null) return;

            if (!plot.IsOccupied)
            {
                Debug.LogWarning($"[PlotController] Cannot harvest empty plot {_plotId}.");
                return;
            }
            if (plot.IsPendingSync)
            {
                Debug.LogWarning($"[PlotController] Plot {_plotId} has a pending sync. Try again in a moment.");
                return;
            }

            GardenManager.Instance.OptimisticHarvest(_plotId);
        }

        private void HandleConsumable()
        {
            var plot = GardenManager.Instance.GetPlot(_plotId);
            if (plot == null) return;

            if (!plot.IsOccupied)
            {
                Debug.LogWarning($"[PlotController] Cannot use consumable on empty plot {_plotId}. Plant a flower first.");
                return;
            }
            if (plot.IsPendingSync)
            {
                Debug.LogWarning($"[PlotController] Plot {_plotId} has a pending sync. Try again in a moment.");
                return;
            }

            var im = InteractionManager.Instance;
            string inventoryItemId = im.ActiveConsumableInventoryItemId;
            string referenceId = im.ActiveConsumableReferenceId;
            string actionType = im.ActiveCareActionType;

            if (string.IsNullOrEmpty(inventoryItemId) || string.IsNullOrEmpty(referenceId) || string.IsNullOrEmpty(actionType))
            {
                Debug.LogError("[PlotController] Consumable mode active but selection data is incomplete.");
                return;
            }

            var inv = InventoryManager.Instance;
            if (inv == null)
            {
                Debug.LogError("[PlotController] InventoryManager.Instance is null. Cannot validate consumable availability.");
                return;
            }

            var entry = inv.FindEntryByReferenceId(referenceId);
            int owned = entry != null ? entry.Quantity : 0;
            if (owned <= 0)
            {
                Debug.LogError($"[PlotController] No '{referenceId}' left in inventory.");
                im.ResetMode();
                return;
            }

            GardenManager.Instance.OptimisticUseConsumable(_plotId, actionType, inventoryItemId, referenceId);

            if (owned <= 1) im.ResetMode();
        }
    }
}
