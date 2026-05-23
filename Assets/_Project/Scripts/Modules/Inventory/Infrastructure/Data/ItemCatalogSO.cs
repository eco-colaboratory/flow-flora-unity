using System.Collections.Generic;
using UnityEngine;

namespace EcoGame.Inventory.Infrastructure.Data
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "EcoGame/Inventory/Item Catalog")]
    public class ItemCatalogSO : ScriptableObject
    {
        [Tooltip("Add all ItemDataSO assets (seeds + consumables + decor) here.")]
        public List<ItemDataSO> AllItems = new List<ItemDataSO>();

        /// <summary>
        /// Looks up a catalog entry by its stable ID (matches the backend table PK
        /// — FlowerTemplate.Id for seeds, Item.Id for consumables, Decor.Id for decor).
        /// </summary>
        public ItemDataSO GetItemByID(string idToFind)
        {
            if (string.IsNullOrEmpty(idToFind)) return null;
            foreach (var entry in AllItems)
            {
                if (entry != null && entry.Id == idToFind) return entry;
            }
            return null;
        }
    }
}
