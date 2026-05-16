using UnityEngine;
using EcoGame.Inventory.Application.Managers;
using EcoGame.Inventory.Presentation.Views;

namespace EcoGame.Inventory.Presentation.Presenters
{
    /// <summary>
    /// Bridges the InventoryManager (Logic) and InventoryView (UI).
    /// Follows MVP pattern.
    /// </summary>
    public class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] private InventoryView _view;

        private void Start()
        {
            if (_view == null) _view = GetComponentInChildren<InventoryView>();

            // Listen to Manager events
            InventoryManager.Instance.OnInventoryUpdated += items => {
                _view.RenderInventory(items, InventoryManager.Instance.GetItemMetadata);
            };

            // Listen to View events
            _view.OnCloseClicked += () => _view.SetVisible(false);
            _view.OnItemSelected += itemId => {
                var metadata = InventoryManager.Instance.GetItemMetadata(itemId);
                _view.UpdateDetails(metadata);
            };
            _view.OnUseClicked += async itemId => {
                var metadata = InventoryManager.Instance.GetItemMetadata(itemId);
                
                bool isSeed = (metadata != null && metadata.Category == EcoGame.Inventory.Domain.Entities.ItemCategory.Seed) || 
                              itemId.ToLower().Contains("seed");

                if (isSeed)
                {
                    // Don't consume the seed right now. Equip it to the planting tool.
                    if (EcoGame.Garden.Application.Managers.InteractionManager.Instance != null)
                    {
                        EcoGame.Garden.Application.Managers.InteractionManager.Instance.SelectSeedToPlant(itemId);
                        _view.SetVisible(false); // Close the bag automatically
                    }
                }
                else if (metadata == null)
                {
                    Debug.LogError($"[InventoryPresenter] Cannot use item '{itemId}' because its metadata is missing from the Catalog.");
                }
                else
                {
                    // Generic item consumption (e.g. food/potion)
                    bool success = await InventoryManager.Instance.UseItem(itemId);
                    if (success)
                    {
                        Debug.Log($"[InventoryPresenter] Successfully used {itemId}");
                    }
                }
            };

            // Initial render
            _view.SetVisible(false);
            RefreshAndRender();
        }

        private void RefreshAndRender()
        {
            var items = InventoryManager.Instance.GetCurrentInventory();
            _view.RenderInventory(items, InventoryManager.Instance.GetItemMetadata);
        }

        public void OpenInventory()
        {
            _view.SetVisible(true);
            RefreshAndRender();
        }
    }
}
