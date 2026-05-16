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
        private Dictionary<string, ItemDefinition> _itemMetadata = new Dictionary<string, ItemDefinition>();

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

        public List<InventoryItem> GetCurrentInventory() => new List<InventoryItem>(_currentInventory);
        
        public ItemDefinition GetItemMetadata(string itemId)
        {
            // In a real app, this would query a central Registry or Addressables
            return null; 
        }
    }
}
