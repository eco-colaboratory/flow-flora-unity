using UnityEngine;
using UnityEngine.UI;
using EcoGame.Inventory.Presentation.Presenters;

namespace EcoGame.Inventory.Presentation.Views
{
    /// <summary>
    /// Attach this script to the UI Button for the Bag icon. 
    /// When clicked, it triggers the InventoryPresenter to open the bag UI.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class InventoryOpener : MonoBehaviour
    {
        [Tooltip("Assign the InventoryPresenter here, or it will be found automatically.")]
        [SerializeField] private InventoryPresenter _presenter;

        private void Start()
        {
            if (_presenter == null)
            {
                _presenter = FindFirstObjectByType<InventoryPresenter>();
            }

            var button = GetComponent<Button>();
            if (button != null)
            {
                button.onClick.AddListener(OpenInventory);
            }
        }

        public void OpenInventory()
        {
            if (_presenter != null)
            {
                Debug.Log("[InventoryOpener] Opening inventory (Bag icon clicked!).");
                _presenter.OpenInventory();
            }
            else
            {
                Debug.LogWarning("[InventoryOpener] Cannot find InventoryPresenter in the scene to open the inventory!");
            }
        }
    }
}