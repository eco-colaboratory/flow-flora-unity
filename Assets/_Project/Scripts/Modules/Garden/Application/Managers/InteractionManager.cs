using UnityEngine;
using UnityEngine.UI; // Required for Image
using EcoGame.Inventory.Application.Managers;

namespace EcoGame.Garden.Application.Managers
{
    public enum InteractionMode 
    {   
        None, 
        Planting, 
        Watering 
    }

    /// <summary>
    /// Manages the current tool or interaction mode selected by the player.
    /// Follows the Singleton pattern for easy access by UI and Scene objects.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }
        
        public InteractionMode CurrentMode { get; private set; } = InteractionMode.None;

        [Header("UI References")]
        [Tooltip("The Image component of the Grow_Icon_UI on the screen.")]
        [SerializeField] private Image _growIconUiImage;

        [Header("Default Planting Tool")]
        [Tooltip("The default sprite to show when no specific seed is selected.")]
        [SerializeField] private Sprite _defaultGrowIcon;

        // Stores the currently selected seed ID from the inventory
        public string ActiveSeedId { get; private set; }

        private void Awake()
        {
            if (Instance == null) 
            {
                Instance = this;
            }
            else 
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Called when the user selects the planting tool (e.g., clicks the Grow_Icon).
        /// </summary>
        public void SelectPlantingTool()
        {
            if (CurrentMode == InteractionMode.Planting)
            {
                ResetMode();
            }
            else
            {
                CurrentMode = InteractionMode.Planting;
                Debug.Log("[InteractionManager] Mode set to: Planting. Please click on a plot.");
            }
        }

        /// <summary>
        /// Called when a seed is "Used" from the Inventory bag.
        /// Turns on planting mode and stores the specific seed to be planted.
        /// </summary>
        public void SelectSeedToPlant(string seedItemId)
        {
            ActiveSeedId = seedItemId;
            CurrentMode = InteractionMode.Planting;

            // Look up the icon from the Inventory System to update our UI button
            if (InventoryManager.Instance != null && _growIconUiImage != null)
            {
                var seedData = InventoryManager.Instance.GetItemData(seedItemId);
                if (seedData != null && seedData.Icon != null)
                {
                    _growIconUiImage.sprite = seedData.Icon;
                }
                else if (seedData == null)
                {
                    Debug.LogError($"[InteractionManager] CRITICAL: Seed '{seedItemId}' is NOT in the Item Catalog! Icon cannot be updated.");
                }
            }

            Debug.Log($"[InteractionManager] Selected seed: {seedItemId} for planting. Mode set to Planting.");
        }

        /// <summary>
        /// Resets the interaction mode back to default.
        /// </summary>
        public void ResetMode()
        {
            CurrentMode = InteractionMode.None;
            ActiveSeedId = null;

            if (_growIconUiImage != null && _defaultGrowIcon != null)
            {
                _growIconUiImage.sprite = _defaultGrowIcon;
            }

            Debug.Log("[InteractionManager] Mode reset to: None.");
        }
    }
}
