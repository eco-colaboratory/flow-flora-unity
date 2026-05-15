using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Garden.Application.Interfaces;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Domain.Services;

namespace EcoGame.Garden.Application.UseCases
{
    /// <summary>
    /// Use case for syncing a batch of care actions with the server.
    /// </summary>
    public class SyncBatchActionsUseCase : IGardenUseCase<SyncBatchActionsRequest, List<PlotState>>
    {
        private readonly IGardenService _gardenService;

        public SyncBatchActionsUseCase(IGardenService gardenService)
        {
            _gardenService = gardenService;
        }

        public async Task<List<PlotState>> ExecuteAsync(SyncBatchActionsRequest request)
        {
            return await _gardenService.SyncBatchActionsAsync(request.UserId, request.Actions);
        }
    }

    public class SyncBatchActionsRequest
    {
        public string UserId { get; set; }
        public List<CareAction> Actions { get; set; }
    }
}
