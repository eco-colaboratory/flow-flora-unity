using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Domain.Services
{
    /// <summary>
    /// Backend contract for garden operations.
    /// Domain types are wire-shape compatible — no separate DTO/mapper layer for now.
    /// </summary>
    public interface IGardenService
    {
        Task<List<Plot>> GetGardenStateAsync(string userId);
        Task<bool> SavePlotStateAsync(string userId, Plot plot);
        Task<List<Plot>> SyncBatchActionsAsync(string userId, List<CareAction> actions);
        Task<List<FlowerTemplate>> GetFlowerTemplatesAsync();
        Task<List<Synergy>> GetSynergiesAsync();
    }
}
