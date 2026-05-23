using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Inventory.Domain.Entities;

namespace EcoGame.Inventory.Domain.Interfaces
{
    /// <summary>
    /// Backend contract for inventory operations.
    /// Master data (FlowerTemplate / Item / Decor metadata) is loaded via the Garden /
    /// Inventory metadata endpoints; this interface focuses on the per-user inventory state.
    /// </summary>
    public interface IInventoryService
    {
        Task<UserInventory> GetInventoryAsync(string userId);
        Task<bool> UseItemAsync(string userId, string inventoryItemId, int quantity = 1);
        Task<List<Item>> GetConsumableDefinitionsAsync();
        Task<List<Decor>> GetDecorDefinitionsAsync();
    }
}
