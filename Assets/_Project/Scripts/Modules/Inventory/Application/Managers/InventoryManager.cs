using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Domain.Interfaces;
using EcoGame.Inventory.Infrastructure.Services;
using EcoGame.Inventory.Application.UseCases;
using EcoGame.Inventory.Infrastructure.Data;

namespace EcoGame.Inventory.Application.Managers
{
    /// <summary>
    /// Orchestrator for the Inventory module.
    /// Holds the player's UserInventory (server snapshot) and coordinates Use Cases.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        public event Action<UserInventory> OnInventoryUpdated;
        public event Action<string, int> OnItemUsed; // referenceId, remainingQuantity

        private IInventoryService _inventoryService;
        private UseItemUseCase _useItemUseCase;
        private UserInventory _currentInventory;

        [Header("Data Catalog")]
        [SerializeField] private ItemCatalogSO _itemCatalog;

        [Header("Settings")]
        [SerializeField] private bool _useMockData = true;
        [SerializeField] private string _currentUserId = "user_default";

        public UserInventory CurrentInventory => _currentInventory;
        public string CurrentUserId => _currentUserId;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            SetupDependencies();
        }

        private void SetupDependencies()
        {
            _inventoryService = _useMockData ? new MockInventoryService() : new MockInventoryService();
            _useItemUseCase = new UseItemUseCase(_inventoryService);
        }

        private async void Start()
        {
            if (_itemCatalog != null)
            {
                Debug.Log($"[InventoryManager] Catalog loaded with {_itemCatalog.AllItems.Count} entries.");
            }
            else
            {
                Debug.LogError("[InventoryManager] Item Catalog is MISSING! Assign 'MainCatalog' in the Inspector.");
            }

            await RefreshInventory();
        }

        public async Task RefreshInventory()
        {
            try
            {
                _currentInventory = await _inventoryService.GetInventoryAsync(_currentUserId);
                OnInventoryUpdated?.Invoke(_currentInventory);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[InventoryManager] RefreshInventory failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Consumes the given inventory entry. Decrements the server-side stack and
        /// triggers any effect registered against the entry's reference ID.
        /// </summary>
        public async Task<bool> UseItem(string inventoryItemId, int quantity = 1)
        {
            var entry = FindEntry(inventoryItemId);
            if (entry == null)
            {
                Debug.LogWarning($"[InventoryManager] UseItem: no entry found with id '{inventoryItemId}'.");
                return false;
            }

            string referenceId = entry.GetReferenceId();
            bool ok = await _useItemUseCase.ExecuteAsync(_currentUserId, inventoryItemId, referenceId, quantity);

            if (ok)
            {
                await RefreshInventory();
                var remaining = FindEntry(inventoryItemId)?.Quantity ?? 0;
                OnItemUsed?.Invoke(referenceId, remaining);
            }
            return ok;
        }

        public void RegisterItemEffect(string referenceId, Action<string> effect)
            => _useItemUseCase.RegisterEffect(referenceId, effect);

        /// <summary>
        /// Optimistic local deduction. `inventoryItemId` is the per-user entry id.
        /// </summary>
        public void LocalRemoveItem(string inventoryItemId, int quantity = 1)
        {
            var entry = FindEntry(inventoryItemId);
            if (entry == null) return;

            entry.Quantity -= quantity;
            if (entry.Quantity < 0) entry.Quantity = 0;
            OnInventoryUpdated?.Invoke(_currentInventory);
            OnItemUsed?.Invoke(entry.GetReferenceId(), entry.Quantity);
        }

        /// <summary>
        /// Rollback helper. Adds quantity back to an existing entry by id.
        /// </summary>
        public void LocalAddItem(string inventoryItemId, int quantity = 1)
        {
            var entry = FindEntry(inventoryItemId);
            if (entry != null)
            {
                entry.Quantity += quantity;
                OnInventoryUpdated?.Invoke(_currentInventory);
            }
        }

        /// <summary>
        /// Optimistic harvest yield grant. Creates a new HarvestProduct entry if one
        /// doesn't yet exist — unlike LocalAddItem which only increments existing entries.
        /// </summary>
        public void LocalGrantHarvestItem(string harvestProductId, int quantity = 1)
        {
            if (_currentInventory == null) return;
            var existing = _currentInventory.Items.Find(
                i => i.Category == ItemCategory.HarvestProduct && i.GetReferenceId() == harvestProductId);
            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                _currentInventory.Items.Add(InventoryItem.ForHarvestProduct(harvestProductId, quantity));
            }
            OnInventoryUpdated?.Invoke(_currentInventory);
        }

        /// <summary>
        /// Harvest rollback helper. Removes quantity from a HarvestProduct entry; prunes when zero.
        /// </summary>
        public void LocalRevokeHarvestItem(string harvestProductId, int quantity = 1)
        {
            if (_currentInventory == null) return;
            var entry = _currentInventory.Items.Find(
                i => i.Category == ItemCategory.HarvestProduct && i.GetReferenceId() == harvestProductId);
            if (entry == null) return;
            entry.Quantity -= quantity;
            if (entry.Quantity <= 0) _currentInventory.Items.Remove(entry);
            OnInventoryUpdated?.Invoke(_currentInventory);
        }

        private InventoryItem FindEntry(string inventoryItemId)
        {
            if (_currentInventory == null) return null;
            return _currentInventory.Items.Find(i => i.Id == inventoryItemId);
        }

        public InventoryItem FindEntryByReferenceId(string referenceId)
        {
            if (_currentInventory == null || string.IsNullOrEmpty(referenceId)) return null;
            return _currentInventory.Items.Find(i => i.GetReferenceId() == referenceId);
        }

        public ItemDataSO GetItemData(string referenceId)
        {
            if (_itemCatalog == null)
            {
                Debug.LogError("[InventoryManager] Item Catalog is not assigned in the Inspector!");
                return null;
            }

            var data = _itemCatalog.GetItemByID(referenceId);
            if (data == null)
            {
                Debug.LogWarning($"[InventoryManager] Reference ID '{referenceId}' not found in catalog. Add it to MainCatalog.AllItems.");
            }
            return data;
        }

        public List<ItemDataSO> GetAllItemDatas()
            => _itemCatalog != null ? _itemCatalog.AllItems : new List<ItemDataSO>();
    }
}
