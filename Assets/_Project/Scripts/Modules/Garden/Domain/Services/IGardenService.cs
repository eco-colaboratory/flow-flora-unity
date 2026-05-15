using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Domain.Services
{
    /// <summary>
    /// Interface for garden-related data services.
    /// Allows swapping between Mock Data and Real API implementations (Dependency Inversion).
    /// </summary>
    public interface IGardenService
    {
        /// <summary>
        /// Retrieves the current state of all plots in the user's garden.
        /// </summary>
        Task<List<PlotState>> GetGardenStateAsync(string userId);

        /// <summary>
        /// Saves the state of a specific plot to the Server or Local storage.
        /// </summary>
        Task<bool> SavePlotStateAsync(string userId, PlotState plot);

        /// <summary>
        /// Sends a batch of care actions (e.g., swiping) to the server.
        /// </summary>
        Task<List<PlotState>> SyncBatchActionsAsync(string userId, List<CareAction> actions);

        /// <summary>
        /// Fetches static plant configuration data from the server for game balancing.
        /// </summary>
        Task<List<PlantDefinition>> GetPlantDefinitionsAsync();
    }
}
