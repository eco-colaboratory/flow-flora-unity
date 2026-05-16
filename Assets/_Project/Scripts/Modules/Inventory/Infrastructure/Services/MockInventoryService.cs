using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Domain.Interfaces;

namespace EcoGame.Inventory.Infrastructure.Services
{
    /// <summary>
    /// Mock implementation of IInventoryService for development purposes.
    /// Simulates network latency and basic CRUD operations.
    /// </summary>
    public class MockInventoryService : IInventoryService
    {
        private List<InventoryItem> _mockInventory;

        public MockInventoryService()
        {
            // Initial mock data
            _mockInventory = new List<InventoryItem>
            {
                new InventoryItem("seed_rose", 5),
                new InventoryItem("seed_sunflower", 3),
                new InventoryItem("fert_basic", 10),
                new InventoryItem("fert_premium", 2)
            };
        }

        public async Task<List<InventoryItem>> GetInventoryAsync()
        {
            Debug.Log("[MockInventoryService] Fetching inventory...");
            await Task.Delay(500); // Simulate network latency
            return new List<InventoryItem>(_mockInventory);
        }

        public async Task<bool> UseItemAsync(string itemId, int quantity = 1)
        {
            Debug.Log($"[MockInventoryService] Using item: {itemId} x{quantity}");
            await Task.Delay(300);

            var item = _mockInventory.Find(i => i.ItemId == itemId);
            if (item != null && item.Quantity >= quantity)
            {
                item.Quantity -= quantity;
                if (item.Quantity <= 0)
                {
                    _mockInventory.Remove(item);
                }
                return true;
            }

            return false;
        }

        public async Task<List<ItemDefinition>> GetItemDefinitionsAsync()
        {
            // Usually definitions would be loaded from a local ScriptableObject-based registry
            // or fetched from the server and cached.
            await Task.Delay(100);
            return new List<ItemDefinition>(); // Placeholder
        }
    }
}
