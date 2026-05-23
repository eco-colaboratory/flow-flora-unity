using UnityEngine;
using EcoGame.Inventory.Domain.Entities;

namespace EcoGame.Inventory.Infrastructure.Data
{
    /// <summary>
    /// ScriptableObject wrapper for inventory catalog entries. Polymorphic — a single
    /// asset describes a Seed (FlowerTemplate), a Consumable (Item), or a Decor.
    /// Replaces the old `_definition: ItemDefinition` shape. The `Category` field is
    /// the discriminator; only the fields relevant to that category are read.
    /// Class name preserved so existing `.asset` GUIDs survive — fields will need to be
    /// re-populated in the Editor (see the Unity config guide).
    /// </summary>
    [CreateAssetMenu(fileName = "NewItemData", menuName = "EcoGame/Inventory/Item Data")]
    public class ItemDataSO : ScriptableObject
    {
        [Header("Identification")]
        [Tooltip("Discriminator. Determines which backend table this entry maps to.")]
        [SerializeField] private ItemCategory _category;

        [Tooltip("Stable ID. Must equal FlowerTemplate.Id / Item.Id / Decor.Id on the server.")]
        [SerializeField] private string _id;

        [Tooltip("Display name shown in UI tooltips and detail panel.")]
        [SerializeField] private string _displayName;

        [TextArea]
        [SerializeField] private string _description;

        [Header("Common Economy")]
        [SerializeField] private int _price;
        [SerializeField] private int _maxStackSize = 99;

        [Header("UI Visuals")]
        [Tooltip("Icon shown in the inventory grid and detail panel.")]
        [SerializeField] private Sprite _icon;

        [Header("Seed-only (Category = Seed)")]
        [Tooltip("Plant prefab spawned in the scene when this seed is planted.")]
        [SerializeField] private GameObject _plantPrefab;

        [Tooltip("Optional. Backend Synergy.Id if this flower is part of a synergy.")]
        [SerializeField] private string _synergyId;

        [Header("Consumable-only (Category = Consumable)")]
        [Tooltip("XP granted to the target plant when this item is used.")]
        [SerializeField] private int _receivedExp;

        [Tooltip("Seconds between uses on the same plot.")]
        [SerializeField] private int _cooldownTime;

        [Tooltip("Sub-type of consumable (Water / Fertilizer / Pesticide).")]
        [SerializeField] private ItemType _consumableType;

        public ItemCategory Category => _category;
        public string Id => _id;
        public string DisplayName => _displayName;
        public string Description => _description;
        public int Price => _price;
        public int MaxStackSize => _maxStackSize;
        public Sprite Icon => _icon;
        public GameObject PlantPrefab => _plantPrefab;
        public string SynergyId => _synergyId;
        public int ReceivedExp => _receivedExp;
        public int CooldownTime => _cooldownTime;
        public ItemType ConsumableType => _consumableType;

        public bool IsConsumable => _category == ItemCategory.Consumable;
        public bool IsSeed => _category == ItemCategory.Seed;
        public bool IsDecor => _category == ItemCategory.Decor;
    }
}
