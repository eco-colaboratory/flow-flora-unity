using System.Collections.Generic;
using UnityEngine;

namespace EcoGame.Inventory.Infrastructure.Data
{
    [CreateAssetMenu(fileName = "ItemCatalog", menuName = "EcoGame/Inventory/Item Catalog")]
    public class ItemCatalogSO : ScriptableObject
    {
        [Tooltip("Add all your ItemDataSO assets here.")]
        public List<ItemDataSO> AllItems = new List<ItemDataSO>();

        /// <summary>
        /// Looks up an ItemDataSO based on the Definition Id.
        /// </summary>
        public ItemDataSO GetItemByID(string idToFind)
        {
            if (string.IsNullOrEmpty(idToFind)) return null;

            foreach (var item in AllItems)
            {
                if (item != null && item.Definition != null && item.Definition.Id == idToFind)
                {
                    return item;
                }
            }
            return null;
        }
    }
}