using System;
using System.Collections.Generic;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// A user's inventory container. Mirrors backend `UserInventory` table.
    /// One inventory per user. Holds slot capacity metadata and the entry list.
    /// </summary>
    [Serializable]
    public class UserInventory
    {
        public string Id;
        public string UserId;
        public int CurrentSlots;
        public List<InventoryItem> Items;

        public UserInventory()
        {
            Items = new List<InventoryItem>();
        }

        public UserInventory(string id, string userId, int currentSlots)
        {
            Id = id;
            UserId = userId;
            CurrentSlots = currentSlots;
            Items = new List<InventoryItem>();
        }
    }
}
