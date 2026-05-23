using System;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// Backend `Item.type` enum: consumable categories only.
    /// Seeds and decor are modelled by separate `FlowerTemplate` / `Decor` entities.
    /// </summary>
    public enum ItemType
    {
        Water,
        Fertilizer,
        Pesticide
    }

    /// <summary>
    /// A consumable item (water, fertilizer, pesticide). Mirrors backend `Item` table.
    /// Carries the gameplay payload (XP granted, cooldown) that the legacy
    /// `PlantDefinition` used to hold.
    /// </summary>
    [Serializable]
    public class Item
    {
        public string Id;
        public string Name;
        public int Price;
        public string ImageUrl;
        public int CooldownTime;   // Seconds between uses
        public ItemType Type;
        public int ReceivedExp;    // XP granted to the target plant when used

        public Item() { }

        public Item(string id, string name, ItemType type, int receivedExp, int cooldownTime)
        {
            Id = id;
            Name = name;
            Type = type;
            ReceivedExp = receivedExp;
            CooldownTime = cooldownTime;
        }
    }
}
