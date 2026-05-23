using UnityEngine;
using EcoGame.Inventory.Application.Managers;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Presentation.Views;

namespace EcoGame.Inventory.Presentation.Presenters
{
    /// <summary>
    /// MVP presenter for the Inventory screen. Bridges InventoryManager and InventoryView.
    /// All user-side identifiers are `InventoryItem.Id` (per-user entry id); catalog
    /// lookups translate that to the polymorphic reference id internally.
    /// </summary>
    public class InventoryPresenter : MonoBehaviour
    {
        [SerializeField] private InventoryView _view;

        private void Start()
        {
            if (_view == null) _view = GetComponentInChildren<InventoryView>();

            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[InventoryPresenter] InventoryManager.Instance is null in Start.");
                return;
            }

            InventoryManager.Instance.OnInventoryUpdated += inv => _view.RenderInventory(inv);

            _view.OnCloseClicked += () => _view.SetVisible(false);

            _view.OnItemSelected += inventoryItemId =>
            {
                var entry = FindEntry(inventoryItemId);
                var data = entry != null ? InventoryManager.Instance.GetItemData(entry.GetReferenceId()) : null;
                _view.UpdateDetails(data);
            };

            _view.OnUseClicked += async inventoryItemId =>
            {
                var entry = FindEntry(inventoryItemId);
                if (entry == null)
                {
                    Debug.LogError($"[InventoryPresenter] Inventory entry '{inventoryItemId}' no longer exists.");
                    return;
                }

                var data = InventoryManager.Instance.GetItemData(entry.GetReferenceId());
                if (data == null)
                {
                    Debug.LogError($"[InventoryPresenter] Reference '{entry.GetReferenceId()}' missing from catalog.");
                    return;
                }

                var interaction = EcoGame.Garden.Application.Managers.InteractionManager.Instance;
                if (interaction == null)
                {
                    Debug.LogError("[InventoryPresenter] InteractionManager.Instance is null. Cannot equip tool.");
                    return;
                }

                if (data.IsSeed)
                {
                    // Equip the planting tool — actual decrement happens when an empty plot is clicked.
                    interaction.SelectSeedToPlant(data.Id);
                    _view.SetVisible(false);
                    return;
                }

                if (data.IsConsumable)
                {
                    // Equip the consumable — actual decrement happens when a planted flower is clicked.
                    interaction.SelectConsumableToUse(entry, data);
                    _view.SetVisible(false);
                    return;
                }

                // Other categories (Decor, etc.): immediate server-side decrement.
                var success = await InventoryManager.Instance.UseItem(inventoryItemId);
                if (success) Debug.Log($"[InventoryPresenter] Used inventory entry {inventoryItemId} ({data.Id}).");
            };

            _view.SetVisible(false);
            RefreshAndRender();
        }

        private InventoryItem FindEntry(string inventoryItemId)
        {
            var inv = InventoryManager.Instance.CurrentInventory;
            return inv != null ? inv.Items.Find(i => i.Id == inventoryItemId) : null;
        }

        private void RefreshAndRender()
        {
            _view.RenderInventory(InventoryManager.Instance.CurrentInventory);
        }

        public void OpenInventory()
        {
            _view.SetVisible(true);
            RefreshAndRender();
        }
    }
}
