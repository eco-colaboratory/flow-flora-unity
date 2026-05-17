using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Domain.Services;
using UnityEngine;

namespace EcoGame.Garden.Infrastructure.Services_MockData
{
    /// <summary>
    /// Mock implementation of IGardenService for development.
    /// Simulates server-authoritative behavior with local delays.
    /// </summary>
    public class MockGardenService : IGardenService
    {
        private List<PlotState> _mockPlots;

        public MockGardenService()
        {
            // Initialize 9 mock plots (3x3 grid)
            _mockPlots = new List<PlotState>();
            for (int i = 0; i < 9; i++)
            {
                _mockPlots.Add(new PlotState($"plot_{i}", i));
            }

            // Pre-plant a flower in the first plot for testing
            _mockPlots[0].Plant("sunflower_01");
            if (_mockPlots[0].CurrentPlant != null)
            {
                _mockPlots[0].CurrentPlant.CurrentXp = 50;
            }
        }

        public async Task<List<PlotState>> GetGardenStateAsync(string userId)
        {
            await Task.Delay(50); // Reduced from 500ms for fast local dev testing
            Debug.Log($"[MockGardenService] Fetched garden state for user: {userId}");
            return _mockPlots;
        }

        public async Task<bool> SavePlotStateAsync(string userId, PlotState plot)
        {
            await Task.Delay(10); // Reduced from 100ms
            Debug.Log($"[MockGardenService] Saved state for plot: {plot.Id} for user: {userId}");
            return true;
        }

        public async Task<List<PlotState>> SyncBatchActionsAsync(string userId, List<CareAction> actions)
        {
            await Task.Delay(50); // Reduced from 800ms to make planting near-instant!
            Debug.Log($"[MockGardenService] Synchronized {actions.Count} care actions for user: {userId}");
            
            foreach (var action in actions)
            {
                var plot = _mockPlots.Find(p => p.Id == action.PlotId);
                if (plot == null) continue;

                if (action.ActionType.StartsWith("PLANT:"))
                {
                    string seedId = action.ActionType.Substring("PLANT:".Length);
                    if (!plot.IsOccupied)
                    {
                        // In mock service, we plant the flower.
                        // We map seed_1 -> sunflower_01, seed_2 -> rose_01 (as mock plant IDs)
                        string plantId = seedId == "seed_2" ? "rose_01" : "sunflower_01";
                        plot.Plant(plantId);
                        Debug.Log($"[MockGardenService] Successfully simulated PLANT of seed '{seedId}' as plant '{plantId}' on plot '{plot.Id}'");
                    }
                    else
                    {
                        Debug.LogWarning($"[MockGardenService] Refused PLANT on plot '{plot.Id}' because it is already occupied!");
                    }
                }
                else if (action.ActionType == "WATER")
                {
                    if (plot.IsOccupied && plot.CurrentPlant != null)
                    {
                        plot.CurrentPlant.LastWateredAt = DateTime.Now;
                        plot.CurrentPlant.CurrentXp += 20;
                        Debug.Log($"[MockGardenService] Successfully simulated WATER on plot '{plot.Id}'");
                    }
                }
                else if (action.ActionType == "FERTILIZE")
                {
                    if (plot.IsOccupied && plot.CurrentPlant != null)
                    {
                        plot.CurrentPlant.LastFertilizedAt = DateTime.Now;
                        plot.CurrentPlant.CurrentXp += 50;
                        Debug.Log($"[MockGardenService] Successfully simulated FERTILIZE on plot '{plot.Id}'");
                    }
                }
            }
            
            return _mockPlots;
        }

        public async Task<List<PlantDefinition>> GetPlantDefinitionsAsync()
        {
            await Task.Delay(30); // Reduced from 300ms
            Debug.Log("[MockGardenService] Fetched plant definitions.");
            return new List<PlantDefinition>
            {
                new PlantDefinition { Id = "sunflower_01", Name = "Sunflower", WateringXp = 20, FertilizingXp = 50, WateringCooldown = 3600, FertilizingCooldown = 7200 },
                new PlantDefinition { Id = "rose_01", Name = "Rose", WateringXp = 15, FertilizingXp = 40, WateringCooldown = 1800, FertilizingCooldown = 3600 }
            };
        }
    }
}
