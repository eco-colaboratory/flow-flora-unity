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
    /// Simulates server-authoritative behavior with brief delays.
    /// </summary>
    public class MockGardenService : IGardenService
    {
        private const string MockGardenId = "garden_default";
        private readonly List<Plot> _mockPlots = new List<Plot>();
        private readonly Dictionary<string, FlowerTemplate> _flowerTemplates = new Dictionary<string, FlowerTemplate>();
        private readonly Dictionary<string, EcoGame.Inventory.Domain.Entities.Item> _consumables = new Dictionary<string, EcoGame.Inventory.Domain.Entities.Item>();

        public MockGardenService()
        {
            SeedFlowerTemplates();
            SeedConsumables();
            SeedPlots();
        }

        private void SeedFlowerTemplates()
        {
            var sunflower = new FlowerTemplate
            {
                Id = "flower_sunflower",
                Name = "Sunflower",
                BasePrice = 50,
                SynergyId = null,
                HarvestProductId = "harvest_sunflower_bloom",
            };
            sunflower.Stages.Add(new StageDefinition { Level = 1, XpRequired = 0, ModelKey = "stage_seedling" });
            sunflower.Stages.Add(new StageDefinition { Level = 4, XpRequired = 100, ModelKey = "stage_young" });
            sunflower.Stages.Add(new StageDefinition { Level = 7, XpRequired = 300, ModelKey = "stage_mature" });

            var rose = new FlowerTemplate
            {
                Id = "flower_rose",
                Name = "Rose",
                BasePrice = 80,
                SynergyId = null,
                HarvestProductId = "harvest_rose_bloom",
            };
            rose.Stages.Add(new StageDefinition { Level = 1, XpRequired = 0, ModelKey = "stage_seedling" });
            rose.Stages.Add(new StageDefinition { Level = 4, XpRequired = 120, ModelKey = "stage_young" });
            rose.Stages.Add(new StageDefinition { Level = 7, XpRequired = 360, ModelKey = "stage_mature" });

            _flowerTemplates[sunflower.Id] = sunflower;
            _flowerTemplates[rose.Id] = rose;
        }

        private void SeedConsumables()
        {
            // Mirrors what MockInventoryService would seed — kept here so plot sync can resolve XP locally.
            var water = new EcoGame.Inventory.Domain.Entities.Item(
                "item_water", "Watering Can",
                EcoGame.Inventory.Domain.Entities.ItemType.Water, receivedExp: 20, cooldownTime: 3600);
            var fert = new EcoGame.Inventory.Domain.Entities.Item(
                "item_fertilizer", "Fertilizer",
                EcoGame.Inventory.Domain.Entities.ItemType.Fertilizer, receivedExp: 50, cooldownTime: 7200);
            var pest = new EcoGame.Inventory.Domain.Entities.Item(
                "item_pesticide", "Pesticide",
                EcoGame.Inventory.Domain.Entities.ItemType.Pesticide, receivedExp: 50, cooldownTime: 7200);

            _consumables[water.Id] = water;
            _consumables[fert.Id] = fert;
            _consumables[pest.Id] = pest;
        }

        private void SeedPlots()
        {
            for (int i = 0; i < 9; i++)
            {
                _mockPlots.Add(new Plot($"plot_{i}", MockGardenId, i));
            }

            // Pre-plant one flower for testing
            var seeded = new PlantedFlower("flower_sunflower", "user_default") { CurrentXp = 50 };
            _mockPlots[0].Plant(seeded);
        }

        public async Task<List<Plot>> GetGardenStateAsync(string userId)
        {
            await Task.Delay(50);
            Debug.Log($"[MockGardenService] Fetched garden state for user: {userId}");
            return _mockPlots.ConvertAll(p => p.DeepCopy());
        }

        public async Task<bool> SavePlotStateAsync(string userId, Plot plot)
        {
            await Task.Delay(10);
            Debug.Log($"[MockGardenService] Saved state for plot: {plot.Id} for user: {userId}");
            return true;
        }

        public async Task<List<Plot>> SyncBatchActionsAsync(string userId, List<CareAction> actions)
        {
            await Task.Delay(50);
            Debug.Log($"[MockGardenService] Synchronized {actions.Count} care actions for user: {userId}");

            foreach (var action in actions)
            {
                var plot = _mockPlots.Find(p => p.Id == action.PlotId);
                if (plot == null) continue;

                switch (action.ActionType)
                {
                    case CareActionType.Plant:
                        TryPlant(plot, action, userId);
                        break;
                    case CareActionType.Water:
                        TryApplyConsumable(plot, action, isWater: true);
                        break;
                    case CareActionType.Fertilize:
                    case CareActionType.Pesticide:
                        TryApplyConsumable(plot, action, isWater: false);
                        break;
                    case CareActionType.Harvest:
                        TryHarvest(plot, action);
                        break;
                }
            }

            return _mockPlots.ConvertAll(p => p.DeepCopy());
        }

        private void TryPlant(Plot plot, CareAction action, string userId)
        {
            if (plot.IsOccupied)
            {
                Debug.LogWarning($"[MockGardenService] Refused PLANT on plot '{plot.Id}' — already occupied.");
                return;
            }
            if (string.IsNullOrEmpty(action.ReferenceId) || !_flowerTemplates.ContainsKey(action.ReferenceId))
            {
                Debug.LogError($"[MockGardenService] PLANT failed — FlowerTemplate '{action.ReferenceId}' not in mock catalog.");
                return;
            }

            var flower = new PlantedFlower(action.ReferenceId, userId);
            plot.Plant(flower);
            Debug.Log($"[MockGardenService] PLANT '{action.ReferenceId}' on plot '{plot.Id}'");
        }

        private void TryApplyConsumable(Plot plot, CareAction action, bool isWater)
        {
            if (!plot.IsOccupied || plot.CurrentPlant == null)
            {
                Debug.LogWarning($"[MockGardenService] Refused {action.ActionType} on plot '{plot.Id}' — empty.");
                return;
            }
            if (string.IsNullOrEmpty(action.ReferenceId) || !_consumables.TryGetValue(action.ReferenceId, out var item))
            {
                Debug.LogError($"[MockGardenService] {action.ActionType} failed — Item '{action.ReferenceId}' not in mock catalog.");
                return;
            }

            plot.CurrentPlant.CurrentXp += item.ReceivedExp;
            if (isWater) plot.CurrentPlant.LastWateredAt = DateTime.UtcNow;
            else plot.CurrentPlant.LastFertilizedAt = DateTime.UtcNow;

            // Recalculate CurrentStage from XP using the flower's stage table (server-authoritative).
            if (_flowerTemplates.TryGetValue(plot.CurrentPlant.FlowerTemplateId, out var template))
            {
                int newStage = template.ComputeStageForXp(plot.CurrentPlant.CurrentXp);
                if (newStage != plot.CurrentPlant.CurrentStage)
                {
                    Debug.Log($"[MockGardenService] Plant on plot '{plot.Id}' advanced to stage {newStage} (was {plot.CurrentPlant.CurrentStage}).");
                    plot.CurrentPlant.CurrentStage = newStage;
                }
            }

            Debug.Log($"[MockGardenService] {action.ActionType} +{item.ReceivedExp} XP on plot '{plot.Id}' (XP={plot.CurrentPlant.CurrentXp})");
        }

        private void TryHarvest(Plot plot, CareAction action)
        {
            if (!plot.IsOccupied || plot.CurrentPlant == null)
            {
                Debug.LogWarning($"[MockGardenService] Refused HARVEST on plot '{plot.Id}' — empty.");
                return;
            }
            plot.Clear();
            Debug.Log($"[MockGardenService] HARVEST confirmed for plot '{plot.Id}'");
        }

        public async Task<List<FlowerTemplate>> GetFlowerTemplatesAsync()
        {
            await Task.Delay(30);
            return new List<FlowerTemplate>(_flowerTemplates.Values);
        }

        public async Task<List<Synergy>> GetSynergiesAsync()
        {
            await Task.Delay(30);
            return new List<Synergy>();
        }
    }
}
