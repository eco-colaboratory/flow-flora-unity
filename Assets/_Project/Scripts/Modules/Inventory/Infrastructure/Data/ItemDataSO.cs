using UnityEngine;
using EcoGame.Inventory.Domain.Entities;

namespace EcoGame.Inventory.Infrastructure.Data
{
    /// <summary>
    /// ScriptableObject wrapper for ItemDefinition to allow configuration in the Unity Editor.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItemData", menuName = "EcoGame/Inventory/Item Data")]
    public class ItemDataSO : ScriptableObject
    {
        [SerializeField] private ItemDefinition _definition;

        public ItemDefinition Definition => _definition;

        /// <summary>
        /// Updates the local definition with data from the server (e.g., balancing changes).
        /// </summary>
        public void UpdateFromServer(ItemDefinition serverData)
        {
            if (_definition == null) return;
            
            _definition.Name = serverData.Name;
            _definition.Description = serverData.Description;
            _definition.MaxStackSize = serverData.MaxStackSize;
            _definition.XpBonus = serverData.XpBonus;
            
            Debug.Log($"[ItemDataSO] Item {_definition.Id} updated from Server.");
        }
    }
}
