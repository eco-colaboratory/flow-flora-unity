using System;
using UnityEngine;

namespace EcoGame.Inventory.Domain.Entities
{
    /// <summary>
    /// Master data definition for any item in the game.
    /// This is pure C# logic (mostly data) that can be easily serialized.
    /// </summary>
    [Serializable]
    public class ItemDefinition
    {
        public string Id;
        public string Name;
        [TextArea(3, 10)]
        public string Description;
        public ItemCategory Category;
        public string IconKey; // Key used to load icon from Addressables or Resources
        public int MaxStackSize = 99;
        public bool IsConsumable => Category == ItemCategory.Seed || Category == ItemCategory.Consumable;

        // Metadata for specific types (can be expanded with sub-classes or a flexible dictionary)
        public string PlantId; // For Seeds: which plant does it grow into?
        public int XpBonus;    // For Consumables: how much XP does it give?
    }
}
