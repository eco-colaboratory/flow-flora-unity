using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Garden.Application.Interfaces;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Domain.Services;

namespace EcoGame.Garden.Application.UseCases
{
    /// <summary>
    /// Use case for retrieving the garden state for a specific user.
    /// </summary>
    public class GetGardenStateUseCase : IGardenUseCase<string, List<PlotState>>
    {
        private readonly IGardenService _gardenService;

        public GetGardenStateUseCase(IGardenService gardenService)
        {
            _gardenService = gardenService;
        }

        public async Task<List<PlotState>> ExecuteAsync(string userId)
        {
            return await _gardenService.GetGardenStateAsync(userId);
        }
    }
}
