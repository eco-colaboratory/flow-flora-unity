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
    public class GetGardenStateUseCase : IGardenUseCase<string, List<Plot>>
    {
        private readonly IGardenService _gardenService;

        public GetGardenStateUseCase(IGardenService gardenService)
        {
            _gardenService = gardenService;
        }

        public Task<List<Plot>> ExecuteAsync(string userId) => _gardenService.GetGardenStateAsync(userId);
    }
}
