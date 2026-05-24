using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Domain.Services;
using EcoGame.Garden.Infrastructure.Services_MockData;
using EcoGame.Garden.Application.UseCases;
using EcoGame.Inventory.Application.Managers;
using EcoGame.Inventory.Domain.Entities;

namespace EcoGame.Garden.Application.Managers
{
    /// <summary>
    /// Orchestrator for the Garden module.
    /// Holds the in-memory plot list (server snapshot) and exposes optimistic write paths.
    /// </summary>
    public class GardenManager : MonoBehaviour
    {
        public static GardenManager Instance { get; private set; }

        public event Action<List<Plot>> OnGardenStateUpdated;
        public event Action<string, string> OnActionSynced; // plotId, actionType

        private IGardenService _gardenService;
        private GetGardenStateUseCase _getGardenStateUseCase;
        private SyncBatchActionsUseCase _syncBatchActionsUseCase;

        private List<Plot> _currentPlots = new List<Plot>();
        private readonly Dictionary<string, FlowerTemplate> _flowerTemplates = new Dictionary<string, FlowerTemplate>();

        [Header("Settings")]
        [SerializeField] private bool _useMockData = true;
        [SerializeField] private string _currentUserId = "user_default";

        public List<Plot> CurrentPlots => _currentPlots;
        public string CurrentUserId => _currentUserId;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else { Destroy(gameObject); return; }

            SetupDependencies();
        }

        private void SetupDependencies()
        {
            _gardenService = _useMockData ? new MockGardenService() : new MockGardenService();
            _getGardenStateUseCase = new GetGardenStateUseCase(_gardenService);
            _syncBatchActionsUseCase = new SyncBatchActionsUseCase(_gardenService);
        }

        private async void Start()
        {
            await InitializeGarden();
            RegisterInventoryHandlers();
        }

        private void RegisterInventoryHandlers()
        {
            if (InventoryManager.Instance == null) return;

            foreach (var entry in InventoryManager.Instance.GetAllItemDatas())
            {
                if (entry == null || string.IsNullOrEmpty(entry.Id)) continue;

                if (entry.Category == ItemCategory.Seed)
                {
                    InventoryManager.Instance.RegisterItemEffect(entry.Id, StartPlantingFlow);
                }
                else if (entry.Category == ItemCategory.Consumable)
                {
                    InventoryManager.Instance.RegisterItemEffect(entry.Id, ApplyConsumableEffect);
                }
            }
        }

        private void StartPlantingFlow(string flowerTemplateId)
        {
            if (InteractionManager.Instance != null)
            {
                InteractionManager.Instance.SelectSeedToPlant(flowerTemplateId);
            }
            else
            {
                Debug.LogError("[GardenManager] InteractionManager instance not found!");
            }
        }

        private void ApplyConsumableEffect(string itemId)
        {
            var data = InventoryManager.Instance != null ? InventoryManager.Instance.GetItemData(itemId) : null;
            int xp = data != null ? data.ReceivedExp : 0;
            Debug.Log($"[GardenManager] Consumable '{itemId}' grants {xp} XP.");
        }

        private async Task InitializeGarden()
        {
            try
            {
                var templates = await _gardenService.GetFlowerTemplatesAsync();
                _flowerTemplates.Clear();
                foreach (var t in templates) _flowerTemplates[t.Id] = t;
                Debug.Log($"[GardenManager] Loaded {templates.Count} flower templates.");

                _currentPlots = await _getGardenStateUseCase.ExecuteAsync(_currentUserId);
                Debug.Log($"[GardenManager] Loaded {_currentPlots.Count} plots for user {_currentUserId}.");

                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] InitializeGarden failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Optimistically plants the given flower on `plotId`. The reference ID is the
        /// FlowerTemplate.Id (matches the seed's catalog Id). Rolls back on server failure.
        /// </summary>
        public async void OptimisticPlant(string plotId, string flowerTemplateId)
        {
            var plot = GetPlot(plotId);
            if (plot == null || plot.IsOccupied || plot.IsPendingSync)
            {
                Debug.LogWarning($"[GardenManager] Cannot plant on plot {plotId}: occupied or pending sync.");
                return;
            }

            // Find the inventory entry that holds this seed (so we can deduct + refund correctly)
            InventoryItem seedEntry = null;
            if (InventoryManager.Instance != null)
            {
                seedEntry = InventoryManager.Instance.FindEntryByReferenceId(flowerTemplateId);
                if (seedEntry == null)
                {
                    Debug.LogError($"[GardenManager] Cannot plant: no seed entry in inventory for '{flowerTemplateId}'.");
                    return;
                }
            }

            // LOCAL PREDICTION
            plot.IsPendingSync = true;
            plot.Plant(new PlantedFlower(flowerTemplateId, _currentUserId));
            if (seedEntry != null) InventoryManager.Instance.LocalRemoveItem(seedEntry.Id, 1);
            OnGardenStateUpdated?.Invoke(_currentPlots);

            // BACKGROUND SYNC
            try
            {
                var action = new CareAction(plotId, CareActionType.Plant, flowerTemplateId);
                var request = new SyncBatchActionsRequest
                {
                    UserId = _currentUserId,
                    Actions = new List<CareAction> { action }
                };

                var updated = await _syncBatchActionsUseCase.ExecuteAsync(request);
                plot.IsPendingSync = false;
                UpdateLocalState(updated);
                OnActionSynced?.Invoke(plotId, CareActionType.Plant);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] Plant sync failed: {ex.Message}. Rolling back.");
                plot.Clear();
                plot.IsPendingSync = false;
                if (seedEntry != null) InventoryManager.Instance.LocalAddItem(seedEntry.Id, 1);
                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
        }

        /// <summary>
        /// Optimistically applies a consumable (water/fertilizer/pesticide) to the
        /// flower on `plotId`. Decrements the chosen inventory entry locally and
        /// syncs the CareAction with the server. Rolls back on failure.
        /// </summary>
        public async void OptimisticUseConsumable(string plotId, string actionType, string inventoryItemId, string referenceId)
        {
            var plot = GetPlot(plotId);
            if (plot == null)
            {
                Debug.LogError($"[GardenManager] OptimisticUseConsumable: plot '{plotId}' not found.");
                return;
            }
            if (!plot.IsOccupied)
            {
                Debug.LogWarning($"[GardenManager] OptimisticUseConsumable: plot {plotId} is empty.");
                return;
            }
            if (plot.IsPendingSync)
            {
                Debug.LogWarning($"[GardenManager] OptimisticUseConsumable: plot {plotId} has a pending sync.");
                return;
            }
            if (InventoryManager.Instance == null)
            {
                Debug.LogError("[GardenManager] InventoryManager.Instance is null.");
                return;
            }

            var entry = InventoryManager.Instance.CurrentInventory?.Items.Find(i => i.Id == inventoryItemId);
            if (entry == null || entry.Quantity <= 0)
            {
                Debug.LogError($"[GardenManager] OptimisticUseConsumable: inventory entry '{inventoryItemId}' missing or empty.");
                return;
            }

            // LOCAL PREDICTION
            plot.IsPendingSync = true;
            InventoryManager.Instance.LocalRemoveItem(inventoryItemId, 1);
            OnGardenStateUpdated?.Invoke(_currentPlots);

            // BACKGROUND SYNC
            try
            {
                var action = new CareAction(plotId, actionType, referenceId);
                var request = new SyncBatchActionsRequest
                {
                    UserId = _currentUserId,
                    Actions = new List<CareAction> { action }
                };

                var updated = await _syncBatchActionsUseCase.ExecuteAsync(request);
                plot.IsPendingSync = false;
                UpdateLocalState(updated);
                OnActionSynced?.Invoke(plotId, actionType);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] Consumable sync failed: {ex.Message}. Rolling back.");
                plot.IsPendingSync = false;
                InventoryManager.Instance.LocalAddItem(inventoryItemId, 1);
                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
        }

        /// <summary>
        /// Optimistically harvests the fully-grown flower on `plotId`.
        /// Clears the plot locally, grants the harvest product to inventory,
        /// syncs with the server, and rolls back on failure.
        /// </summary>
        public async void OptimisticHarvest(string plotId)
        {
            var plot = GetPlot(plotId);
            if (plot == null || !plot.IsOccupied || plot.IsPendingSync)
            {
                Debug.LogWarning($"[GardenManager] Cannot harvest plot {plotId}: empty, missing, or pending sync.");
                return;
            }

            var plant = plot.CurrentPlant;
            if (!_flowerTemplates.TryGetValue(plant.FlowerTemplateId, out var template))
            {
                Debug.LogError($"[GardenManager] OptimisticHarvest: FlowerTemplate '{plant.FlowerTemplateId}' not found.");
                return;
            }

            if (plant.CurrentStage < template.MaxStageLevel)
            {
                Debug.LogWarning($"[GardenManager] Plot {plotId}: plant at stage {plant.CurrentStage}, max is {template.MaxStageLevel}. Not ready to harvest.");
                return;
            }

            string harvestProductId = template.HarvestProductId;
            if (string.IsNullOrEmpty(harvestProductId))
            {
                Debug.LogError($"[GardenManager] FlowerTemplate '{template.Id}' has no HarvestProductId.");
                return;
            }

            // LOCAL PREDICTION
            var plantSnapshot = plant.DeepCopy();
            plot.IsPendingSync = true;
            plot.Clear();
            InventoryManager.Instance?.LocalGrantHarvestItem(harvestProductId, 1);
            OnGardenStateUpdated?.Invoke(_currentPlots);

            // BACKGROUND SYNC
            try
            {
                var action = new CareAction(plotId, CareActionType.Harvest, harvestProductId);
                var request = new SyncBatchActionsRequest
                {
                    UserId = _currentUserId,
                    Actions = new List<CareAction> { action }
                };

                var updated = await _syncBatchActionsUseCase.ExecuteAsync(request);
                plot.IsPendingSync = false;
                UpdateLocalState(updated);
                OnActionSynced?.Invoke(plotId, CareActionType.Harvest);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] Harvest sync failed: {ex.Message}. Rolling back.");
                plot.Plant(plantSnapshot);
                plot.IsPendingSync = false;
                InventoryManager.Instance?.LocalRevokeHarvestItem(harvestProductId, 1);
                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
        }

        public async void SyncActions(List<CareAction> actions)
        {
            if (actions == null || actions.Count == 0) return;

            try
            {
                var request = new SyncBatchActionsRequest { UserId = _currentUserId, Actions = actions };
                var updated = await _syncBatchActionsUseCase.ExecuteAsync(request);
                UpdateLocalState(updated);

                foreach (var a in actions) OnActionSynced?.Invoke(a.PlotId, a.ActionType);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] SyncActions failed: {ex.Message}");
            }
        }

        private void UpdateLocalState(List<Plot> updated)
        {
            _currentPlots = updated;
            OnGardenStateUpdated?.Invoke(_currentPlots);
        }

        public Plot GetPlot(string plotId) => _currentPlots.Find(p => p.Id == plotId);

        public FlowerTemplate GetFlowerTemplate(string id)
            => _flowerTemplates.TryGetValue(id, out var t) ? t : null;
    }
}
