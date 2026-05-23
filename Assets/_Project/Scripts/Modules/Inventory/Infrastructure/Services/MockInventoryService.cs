using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Entities;
using EcoGame.Inventory.Domain.Interfaces;

namespace EcoGame.Inventory.Infrastructure.Services
{
    /// <summary>
    /// Mock IInventoryService impl. Holds one UserInventory per user in-memory.
    /// </summary>
    public class MockInventoryService : IInventoryService
    {
        private readonly Dictionary<string, UserInventory> _inventoriesByUser = new Dictionary<string, UserInventory>();
        private readonly List<Item> _consumables;
        private readonly List<Decor> _decors;

        public MockInventoryService()
        {
            _consumables = new List<Item>
            {
                new Item("item_water",      "Watering Can", ItemType.Water,      20, 3600),
                new Item("item_fertilizer", "Fertilizer",   ItemType.Fertilizer, 50, 7200),
                new Item("item_pesticide",  "Pesticide",    ItemType.Pesticide,  50, 7200),
            };

            _decors = new List<Decor>
            {
                new Decor("decor_lantern", "Vietnamese Lantern", 30),
            };
        }

        private UserInventory GetOrCreate(string userId)
        {
            if (_inventoriesByUser.TryGetValue(userId, out var existing)) return existing;

            var inv = new UserInventory($"inv_{userId}", userId, currentSlots: 20);
            // Default starter pack
            inv.Items.Add(InventoryItem.ForSeed("flower_sunflower", 10));
            inv.Items.Add(InventoryItem.ForSeed("flower_rose", 5));
            inv.Items.Add(InventoryItem.ForConsumable("item_water", 20));
            inv.Items.Add(InventoryItem.ForConsumable("item_fertilizer", 5));

            _inventoriesByUser[userId] = inv;
            return inv;
        }

        public async Task<UserInventory> GetInventoryAsync(string userId)
        {
            Debug.Log($"[MockInventoryService] Fetching inventory for user: {userId}");
            await Task.Delay(50);
            return GetOrCreate(userId);
        }

        public async Task<bool> UseItemAsync(string userId, string inventoryItemId, int quantity = 1)
        {
            await Task.Delay(30);
            var inv = GetOrCreate(userId);
            var entry = inv.Items.Find(i => i.Id == inventoryItemId);
            if (entry == null || entry.Quantity < quantity)
            {
                Debug.LogWarning($"[MockInventoryService] UseItem failed — entry '{inventoryItemId}' missing or insufficient.");
                return false;
            }

            entry.Quantity -= quantity;
            if (entry.Quantity <= 0) inv.Items.Remove(entry);
            return true;
        }

        public async Task<List<Item>> GetConsumableDefinitionsAsync()
        {
            await Task.Delay(20);
            return new List<Item>(_consumables);
        }

        public async Task<List<Decor>> GetDecorDefinitionsAsync()
        {
            await Task.Delay(20);
            return new List<Decor>(_decors);
        }
    }
}
