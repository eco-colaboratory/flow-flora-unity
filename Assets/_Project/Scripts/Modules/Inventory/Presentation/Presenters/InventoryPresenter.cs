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
                bool success = await InventoryManager.Instance.UseItem(itemId);
                if (success)
                {
                    Debug.Log($"[InventoryPresenter] Successfully used {itemId}");
                }
            };

            // Initial render
            _view.RenderInventory(InventoryManager.Instance.GetCurrentInventory(), InventoryManager.Instance.GetItemMetadata);
            _view.SetVisible(false); // Hide by default
        }

        public void OpenInventory()
        {
            _view.SetVisible(true);
            _view.RenderInventory(InventoryManager.Instance.GetCurrentInventory(), InventoryManager.Instance.GetItemMetadata);
        }
    }
}
