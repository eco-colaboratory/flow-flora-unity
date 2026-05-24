using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using EcoGame.Inventory.Application.Managers;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Infrastructure.Data;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Application.Managers
{
    public enum InteractionMode
    {
        None,
        Planting,
        UsingConsumable,
        Harvesting,
    }

    /// <summary>
    /// Tracks the player's currently equipped tool — either a seed (Planting) or
    /// a consumable (UsingConsumable). The Active Tool Icon on the HUD mirrors the
    /// last selection from the Bag UI; the next plot click applies that tool.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }

        public InteractionMode CurrentMode { get; private set; } = InteractionMode.None;

        [Header("UI References")]
        [Tooltip("HUD icon that shows whichever tool is currently equipped (seed or consumable).")]
        [FormerlySerializedAs("_growIconUiImage")]
        [SerializeField] private Image _activeToolIcon;

        [Header("Defaults")]
        [Tooltip("Sprite shown when no tool is equipped.")]
        [FormerlySerializedAs("_defaultGrowIcon")]
        [SerializeField] private Sprite _defaultIcon;

        // Seed-only state
        public string ActiveSeedId { get; private set; }

        // Consumable-only state
        public string ActiveConsumableInventoryItemId { get; private set; }
        public string ActiveConsumableReferenceId { get; private set; }
        public string ActiveCareActionType { get; private set; }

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
        /// Equip a seed for planting. Inventory is not decremented until the player
        /// actually clicks an empty plot.
        /// </summary>
        public void SelectSeedToPlant(string seedItemId)
        {
            ActiveSeedId = seedItemId;
            ClearConsumableSelection();
            CurrentMode = InteractionMode.Planting;
            UpdateActiveToolIcon(seedItemId);

            Debug.Log($"[InteractionManager] Equipped seed '{seedItemId}'. Click an empty plot to plant.");
        }

        /// <summary>
        /// Equip a consumable (water/fertilizer/pesticide). Inventory is not
        /// decremented until the player actually clicks a planted flower.
        /// </summary>
        public void SelectConsumableToUse(InventoryItem entry, ItemDataSO data)
        {
            if (entry == null || data == null)
            {
                Debug.LogError("[InteractionManager] SelectConsumableToUse called with null entry or data.");
                return;
            }
            if (!data.IsConsumable)
            {
                Debug.LogError($"[InteractionManager] '{data.Id}' is not a Consumable.");
                return;
            }

            ActiveConsumableInventoryItemId = entry.Id;
            ActiveConsumableReferenceId = data.Id;
            ActiveCareActionType = MapToCareActionType(data.ConsumableType);
            ActiveSeedId = null;
            CurrentMode = InteractionMode.UsingConsumable;
            UpdateActiveToolIcon(data.Id);

            Debug.Log($"[InteractionManager] Equipped consumable '{data.Id}' ({ActiveCareActionType}). Click a planted flower to apply.");
        }

        /// <summary>
        /// Enter harvest mode. The next click (or swipe) on a max-stage plot will harvest it.
        /// </summary>
        public void SelectHarvestMode()
        {
            CurrentMode = InteractionMode.Harvesting;
            ActiveSeedId = null;
            ClearConsumableSelection();
            if (_activeToolIcon != null && _defaultIcon != null)
                _activeToolIcon.sprite = _defaultIcon;
            Debug.Log("[InteractionManager] Harvest mode selected.");
        }

        /// <summary>
        /// Clear the equipped tool. HUD icon returns to the default sprite.
        /// </summary>
        public void ResetMode()
        {
            CurrentMode = InteractionMode.None;
            ActiveSeedId = null;
            ClearConsumableSelection();

            if (_activeToolIcon != null && _defaultIcon != null)
            {
                _activeToolIcon.sprite = _defaultIcon;
            }

            Debug.Log("[InteractionManager] Mode reset to None.");
        }

        private void ClearConsumableSelection()
        {
            ActiveConsumableInventoryItemId = null;
            ActiveConsumableReferenceId = null;
            ActiveCareActionType = null;
        }

        private void UpdateActiveToolIcon(string referenceId)
        {
            if (_activeToolIcon == null)
            {
                Debug.LogWarning("[InteractionManager] Active Tool Icon Image reference is missing on the Inspector.");
                return;
            }
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[InteractionManager] InventoryManager.Instance is null. Cannot resolve tool icon.");
                return;
            }

            var data = InventoryManager.Instance.GetItemData(referenceId);
            if (data == null)
            {
                Debug.LogError($"[InteractionManager] CRITICAL: '{referenceId}' is NOT in the Item Catalog. Icon cannot update.");
                return;
            }
            if (data.Icon == null)
            {
                Debug.LogError($"[InteractionManager] CRITICAL: Icon sprite missing on ItemDataSO '{referenceId}'.");
                return;
            }

            _activeToolIcon.sprite = data.Icon;
        }

        private static string MapToCareActionType(ItemType type)
        {
            switch (type)
            {
                case ItemType.Water: return CareActionType.Water;
                case ItemType.Fertilizer: return CareActionType.Fertilize;
                case ItemType.Pesticide: return CareActionType.Pesticide;
                default:
                    Debug.LogError($"[InteractionManager] Unknown ItemType '{type}'. Defaulting to WATER.");
                    return CareActionType.Water;
            }
        }
    }
}
