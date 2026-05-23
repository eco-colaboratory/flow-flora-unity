using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Inventory.Domain.Interfaces;

namespace EcoGame.Inventory.Application.UseCases
{
    /// <summary>
    /// Use case for consuming an inventory entry.
    /// `inventoryItemId` is the per-user `InventoryItem.Id` (not the FlowerTemplate /
    /// Item / Decor reference ID). Effects are keyed by the reference ID so callers
    /// register once per definition regardless of which user owns the stack.
    /// </summary>
    public class UseItemUseCase
    {
        private readonly IInventoryService _inventoryService;
        private readonly Dictionary<string, Action<string>> _effectsByReferenceId = new Dictionary<string, Action<string>>();

        public UseItemUseCase(IInventoryService inventoryService)
        {
            _inventoryService = inventoryService;
        }

        public void RegisterEffect(string referenceId, Action<string> effect)
            => _effectsByReferenceId[referenceId] = effect;

        public async Task<bool> ExecuteAsync(string userId, string inventoryItemId, string referenceId, int quantity = 1)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(inventoryItemId) || quantity <= 0)
            {
                Debug.LogWarning("[UseItemUseCase] Invalid parameters.");
                return false;
            }

            bool ok = await _inventoryService.UseItemAsync(userId, inventoryItemId, quantity);
            if (!ok)
            {
                Debug.LogError($"[UseItemUseCase] Server rejected use of inventory entry: {inventoryItemId}");
                return false;
            }

            TriggerEffect(referenceId);
            return true;
        }

        private void TriggerEffect(string referenceId)
        {
            if (string.IsNullOrEmpty(referenceId)) return;
            if (_effectsByReferenceId.TryGetValue(referenceId, out var effect)) effect.Invoke(referenceId);
        }
    }
}
