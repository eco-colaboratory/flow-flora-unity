using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Domain.Interfaces;
using EcoGame.Inventory.Infrastructure.Services;
using EcoGame.Inventory.Application.UseCases;

namespace EcoGame.Inventory.Application.Managers
{
    /// <summary>
    /// Orchestrator for the Inventory module.
    /// Manages the player's bag state and coordinates with Use Cases and Services.
    /// </summary>
    public class InventoryManager : MonoBehaviour
    {
        public static InventoryManager Instance { get; private set; }

        // Events for UI notification
        public event Action<List<InventoryItem>> OnInventoryUpdated;
        public event Action<string, int> OnItemUsed; // ItemId, RemainingQuantity

        private IInventoryService _inventoryService;
        private UseItemUseCase _useItemUseCase;

        private List<InventoryItem> _currentInventory = new List<InventoryItem>();

        [Header("Data Catalog")]
        [SerializeField] private EcoGame.Inventory.Infrastructure.Data.ItemCatalogSO _itemCatalog;

        [Header("Settings")]
        [SerializeField] private bool _useMockData = true;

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
            if (_useMockData)
            {
                _inventoryService = new MockInventoryService();
            }
            else
            {
                // _inventoryService = new APIInventoryService();
                _inventoryService = new MockInventoryService();
            }

            _useItemUseCase = new UseItemUseCase(_inventoryService);
        }

        private async void Start()
        {
            if (_itemCatalog != null)
            {
                Debug.Log($"[InventoryManager] Catalog loaded with {_itemCatalog.AllItems.Count} items.");
            }
            else
            {
                Debug.LogError("[InventoryManager] Item Catalog is MISSING! Please assign it in the Inspector.");
            }
            
            await RefreshInventory();
        }

        /// <summary>
        /// Fetches the latest inventory state from the service.
        /// </summary>
        public async Task RefreshInventory()
        {
            Debug.Log("[InventoryManager] Refreshing inventory...");
            try
            {
                _currentInventory = await _inventoryService.GetInventoryAsync();
                OnInventoryUpdated?.Invoke(_currentInventory);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[InventoryManager] Failed to refresh inventory: {ex.Message}");
            }
        }

        /// <summary>
        /// Attempts to use an item from the bag.
        /// </summary>
        public async Task<bool> UseItem(string itemId, int quantity = 1)
        {
            Debug.Log($"[InventoryManager] Attempting to use item: {itemId}");
            
            bool success = await _useItemUseCase.ExecuteAsync(itemId, quantity);
            
            if (success)
            {
                // Update local state prediction or wait for full refresh
                // For now, let's just refresh to ensure sync
                await RefreshInventory();
                
                var remaining = _currentInventory.Find(i => i.ItemId == itemId)?.Quantity ?? 0;
                OnItemUsed?.Invoke(itemId, remaining);
            }
            
            return success;
        }

        /// <summary>
        /// Registers a callback for when a specific item is used.
        /// Useful for cross-module integration (e.g., Garden module).
        /// </summary>
        public void RegisterItemEffect(string itemId, Action<string> effect)
        {
            _useItemUseCase.RegisterEffect(itemId, effect);
        }

        /// <summary>
        /// Removes an item locally for Optimistic UI prediction.
        /// </summary>
        public void LocalRemoveItem(string itemId, int quantity = 1)
        {
            var item = _currentInventory.Find(i => i.ItemId == itemId);
            if (item != null)
            {
                item.Quantity -= quantity;
                if (item.Quantity < 0) item.Quantity = 0;
                OnInventoryUpdated?.Invoke(_currentInventory);
                OnItemUsed?.Invoke(itemId, item.Quantity);
            }
        }

        /// <summary>
        /// Adds an item locally. Used for Rollback if server sync fails.
        /// </summary>
        public void LocalAddItem(string itemId, int quantity = 1)
        {
            var item = _currentInventory.Find(i => i.ItemId == itemId);
            if (item != null)
            {
                item.Quantity += quantity;
            }
            else
            {
                _currentInventory.Add(new InventoryItem(itemId, quantity));
            }
            OnInventoryUpdated?.Invoke(_currentInventory);
        }

        public List<InventoryItem> GetCurrentInventory() => new List<InventoryItem>(_currentInventory);
        
        public EcoGame.Inventory.Infrastructure.Data.ItemDataSO GetItemData(string itemId)
        {
            if (_itemCatalog != null)
            {
                var data = _itemCatalog.GetItemByID(itemId);
                if (data == null)
                {
                    Debug.LogWarning($"[InventoryManager] Item ID '{itemId}' not found in Item Catalog! Please add it to the AllItems list in the Catalog asset.");
                }
                return data;
            }
            Debug.LogError("[InventoryManager] Item Catalog is not assigned in the Inspector!");
            return null;
        }

        public List<EcoGame.Inventory.Infrastructure.Data.ItemDataSO> GetAllItemDatas()
        {
            if (_itemCatalog != null)
                return _itemCatalog.AllItems;
            return new List<EcoGame.Inventory.Infrastructure.Data.ItemDataSO>();
        }

        public ItemDefinition GetItemMetadata(string itemId)
        {
            var data = GetItemData(itemId);
            return data != null ? data.Definition : null;
        }
    }
}
