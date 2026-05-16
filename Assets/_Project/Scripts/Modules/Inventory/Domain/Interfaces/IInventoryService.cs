using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Inventory.Domain.Entities;

namespace EcoGame.Inventory.Domain.Interfaces
{
    /// <summary>
    /// Interface for inventory data operations. 
    /// Decouples the Application layer from the Infrastructure (APIs, Mocks).
    /// </summary>
    public interface IInventoryService
    {
        /// <summary>
        /// Fetches the current player's inventory from the backend.
        /// </summary>
        Task<List<InventoryItem>> GetInventoryAsync();

        /// <summary>
        /// Notifies the backend that an item has been used.
        /// </summary>
        /// <returns>True if the operation was successful on the server.</returns>
        Task<bool> UseItemAsync(string itemId, int quantity = 1);

        /// <summary>
        /// Fetches master item definitions (metadata) from the backend for syncing.
        /// </summary>
        Task<List<ItemDefinition>> GetItemDefinitionsAsync();
    }
}
