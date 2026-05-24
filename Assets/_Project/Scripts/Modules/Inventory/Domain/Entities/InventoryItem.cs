using System;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// A single entry in a user's inventory. Mirrors backend `InventoryItem` table.
    /// Polymorphic: exactly one of FlowerTemplateId / ItemId / DecorId is non-null,
    /// matching the backend's three nullable foreign keys.
    /// `Category` discriminates which slot is populated.
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        public string Id;
        public string InventoryId;
        public string FlowerTemplateId;   // Non-null if Category == Seed
        public string ItemId;             // Non-null if Category == Consumable
        public string DecorId;            // Non-null if Category == Decor
        public int Quantity;
        public ItemCategory Category;

        public InventoryItem() { }

        public static InventoryItem ForSeed(string flowerTemplateId, int quantity)
            => new InventoryItem
            {
                Id = Guid.NewGuid().ToString(),
                FlowerTemplateId = flowerTemplateId,
                Quantity = quantity,
                Category = ItemCategory.Seed
            };

        public static InventoryItem ForConsumable(string itemId, int quantity)
            => new InventoryItem
            {
                Id = Guid.NewGuid().ToString(),
                ItemId = itemId,
                Quantity = quantity,
                Category = ItemCategory.Consumable
            };

        public static InventoryItem ForDecor(string decorId, int quantity)
            => new InventoryItem
            {
                Id = Guid.NewGuid().ToString(),
                DecorId = decorId,
                Quantity = quantity,
                Category = ItemCategory.Decor
            };

        public static InventoryItem ForHarvestProduct(string itemId, int quantity)
            => new InventoryItem
            {
                Id = Guid.NewGuid().ToString(),
                ItemId = itemId,
                Quantity = quantity,
                Category = ItemCategory.HarvestProduct
            };

        /// <summary>
        /// Returns the active reference ID regardless of category.
        /// Useful for catalog lookups when the caller doesn't care which kind it is.
        /// </summary>
        public string GetReferenceId()
        {
            switch (Category)
            {
                case ItemCategory.Seed: return FlowerTemplateId;
                case ItemCategory.Consumable: return ItemId;
                case ItemCategory.Decor: return DecorId;
                case ItemCategory.HarvestProduct: return ItemId;
                default: return null;
            }
        }
    }
}
