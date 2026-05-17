using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Interfaces;

namespace EcoGame.Inventory.Application.UseCases
{
    /// <summary>
    /// Use case for using an item from the inventory.
    /// Encapsulates the business logic of item consumption.
    /// </summary>
    public class UseItemUseCase
    {
        private readonly IInventoryService _inventoryService;
        private readonly Dictionary<string, Action<string>> _itemEffects = new Dictionary<string, Action<string>>();

        public UseItemUseCase(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        /// <summary>
        /// Registers a handler for a specific item ID or category.
        /// </summary>
        public void RegisterEffect(string itemId, Action<string> effect)
        {
            _itemEffects[itemId] = effect;
        }

        /// <summary>
        /// Executes the use item logic.
        /// </summary>
        public async Task<bool> ExecuteAsync(string itemId, int quantity = 1)
        {
            // 1. Basic validation
            if (string.IsNullOrEmpty(itemId) || quantity <= 0)
            {
                Debug.LogWarning("[UseItemUseCase] Invalid usage parameters.");
                return false;
            }

            // 2. Perform backend operation
            bool serverSuccess = await _inventoryService.UseItemAsync(itemId, quantity);

            if (!serverSuccess)
            {
                Debug.LogError($"[UseItemUseCase] Server failed to use item: {itemId}");
                return false;
            }

            // 3. Trigger side effects (e.g., applying fertilizer effects in Garden)
            // This could be done via events or a mediator
            TriggerItemEffect(itemId);

            return true;
        }

        private void TriggerItemEffect(string itemId)
        {
            if (_itemEffects.TryGetValue(itemId, out var effect))
            {
                effect.Invoke(itemId);
            }
            else
            {
                Debug.Log($"[UseItemUseCase] No specific effect registered for: {itemId}");
            }
        }
    }
}
