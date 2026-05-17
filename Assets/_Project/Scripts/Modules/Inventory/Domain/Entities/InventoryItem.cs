using System;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// Represents an instance of an item in the player's inventory.
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        public string ItemId;
        public int Quantity;

        public InventoryItem(string itemId, int quantity)
        {
            ItemId = itemId;
            Quantity = quantity;
        }
    }
}
