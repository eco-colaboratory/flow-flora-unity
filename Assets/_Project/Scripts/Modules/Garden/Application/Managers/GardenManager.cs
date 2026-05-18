using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Domain.Services;
using EcoGame.Garden.Infrastructure.Services_MockData;
using EcoGame.Garden.Application.UseCases;
using EcoGame.Inventory.Application.Managers;

namespace EcoGame.Garden.Application.Managers
{
    /// <summary>
    /// Orchestrator for the Garden module. 
    /// Manages plot states and coordinates between the UI and Application Use Cases.
    /// Follows SOLID by delegating business logic to Use Cases.
    /// </summary>
    public class GardenManager : MonoBehaviour
    {
        public static GardenManager Instance { get; private set; }

        // Events for UI notification (Presentation Layer)
        public event Action<List<PlotState>> OnGardenStateUpdated;
        public event Action<string, string> OnActionSynced; // PlotId, ActionType

        private IGardenService _gardenService;
        private GetGardenStateUseCase _getGardenStateUseCase;
        private SyncBatchActionsUseCase _syncBatchActionsUseCase;

        private List<PlotState> _currentPlots = new List<PlotState>();
        public List<PlotState> CurrentPlots => _currentPlots;
        private Dictionary<string, PlantDefinition> _plantMetadata = new Dictionary<string, PlantDefinition>();

        [Header("Settings")]
        [SerializeField] private bool _useMockData = true;
        [SerializeField] private string _currentUserId = "user_default";

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);

            SetupDependencies();
        }

        private void SetupDependencies()
        {
            // Simple Dependency Injection
            if (_useMockData)
            {
                _gardenService = new MockGardenService();
            }
            else
            {
                // _gardenService = new APIGardenService(); // Future implementation
                _gardenService = new MockGardenService(); 
            }

            // Initialize Use Cases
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

            var allItems = InventoryManager.Instance.GetAllItemDatas();
            
            foreach (var item in allItems)
            {
                if (item == null || item.Definition == null) continue;

                var itemId = item.Definition.Id;
                var category = item.Definition.Category;

                if (category == EcoGame.Inventory.Domain.Entities.ItemCategory.Seed)
                {
                    InventoryManager.Instance.RegisterItemEffect(itemId, (id) => StartPlantingFlow(id));
                }
                else if (category == EcoGame.Inventory.Domain.Entities.ItemCategory.Consumable)
                {
                    // For now, assume consumables are fertilizers
                    InventoryManager.Instance.RegisterItemEffect(itemId, (id) => ApplyFertilizerEffect(id));
                }
            }
        }

        private void StartPlantingFlow(string itemId)
        {
            if (InteractionManager.Instance != null)
            {
                InteractionManager.Instance.SelectSeedToPlant(itemId);
                Debug.Log($"[GardenManager] Started planting flow for seed: {itemId}");
            }
            else
            {
                Debug.LogError("[GardenManager] InteractionManager instance not found!");
            }
        }

        private void ApplyFertilizerEffect(string itemId)
        {
            var metadata = InventoryManager.Instance.GetItemMetadata(itemId);
            int xp = metadata != null ? metadata.XpBonus : 10;

            Debug.Log($"[GardenManager] Applying {xp} XP effect for: {itemId}");
            // In a real implementation, this could apply XP to the current selected plant
        }

        /// <summary>
        /// Initializes the garden by fetching metadata and current plot states.
        /// </summary>
        private async Task InitializeGarden()
        {
            Debug.Log("[GardenManager] Initializing garden...");

            try 
            {
                // 1. Sync Metadata
                var definitions = await _gardenService.GetPlantDefinitionsAsync();
                foreach (var def in definitions)
                {
                    _plantMetadata[def.Id] = def;
                }
                Debug.Log($"[GardenManager] Loaded {definitions.Count} plant definitions.");

                // 2. Load Garden State via Use Case
                _currentPlots = await _getGardenStateUseCase.ExecuteAsync(_currentUserId);
                Debug.Log($"[GardenManager] Loaded {_currentPlots.Count} plots for user {_currentUserId}.");

                // Notify UI
                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] Failed to initialize garden: {ex.Message}");
            }
        }

        /// <summary>
        /// Performs Client-Side Prediction for planting a seed.
        /// </summary>
        public async void OptimisticPlant(string plotId, string seedId)
        {
            var plot = GetPlotState(plotId);
            if (plot == null || plot.IsOccupied || plot.IsPendingSync)
            {
                Debug.LogWarning($"[GardenManager] Cannot plant on plot {plotId}. Either occupied or pending sync.");
                return;
            }

            Debug.Log($"[GardenManager] Optimistic plant: {seedId} on plot {plotId}");

            // 1. LOCAL PREDICTION (Optimistic)
            plot.IsPendingSync = true;
            plot.Plant(seedId);
            
            // Deduct from inventory instantly
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.LocalRemoveItem(seedId, 1);
            }
            
            // Trigger UI update
            OnGardenStateUpdated?.Invoke(_currentPlots);

            // 2. BACKGROUND SYNC
            try
            {
                var action = new CareAction(plotId, "PLANT", seedId);
                var request = new SyncBatchActionsRequest 
                { 
                    UserId = _currentUserId, 
                    Actions = new List<CareAction> { action } 
                };

                var updatedPlots = await _syncBatchActionsUseCase.ExecuteAsync(request);
                
                // 3. SUCCESS RECONCILIATION
                plot.IsPendingSync = false;
                UpdateLocalState(updatedPlots);
                OnActionSynced?.Invoke(plotId, "PLANT");
                Debug.Log($"[GardenManager] Plant sync successful for plot {plotId}");
            }
            catch (Exception ex)
            {
                // 3. FAILURE ROLLBACK
                Debug.LogError($"[GardenManager] Plant sync failed: {ex.Message}. Rolling back.");
                
                plot.Clear();
                plot.IsPendingSync = false;
                
                // Refund the seed
                if (InventoryManager.Instance != null)
                {
                    InventoryManager.Instance.LocalAddItem(seedId, 1);
                }
                
                OnGardenStateUpdated?.Invoke(_currentPlots);
            }
        }

        /// <summary>
        /// Handles a batch of care actions from the UI.
        /// </summary>
        public async void SyncActions(List<CareAction> actions)
        {
            if (actions == null || actions.Count == 0) return;

            Debug.Log($"[GardenManager] Syncing {actions.Count} actions via Use Case...");
            
            try
            {
                var request = new SyncBatchActionsRequest 
                { 
                    UserId = _currentUserId, 
                    Actions = actions 
                };

                var updatedPlots = await _syncBatchActionsUseCase.ExecuteAsync(request);
                
                // Reconciliation
                UpdateLocalState(updatedPlots);

                foreach (var action in actions)
                {
                    OnActionSynced?.Invoke(action.PlotId, action.ActionType);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"[GardenManager] Sync failed: {ex.Message}");
            }
        }

        private void UpdateLocalState(List<PlotState> updatedPlots)
        {
            _currentPlots = updatedPlots;
            OnGardenStateUpdated?.Invoke(_currentPlots);
            Debug.Log("[GardenManager] Local state reconciled with server data.");
        }

        public PlotState GetPlotState(string plotId)
        {
            return _currentPlots.Find(p => p.Id == plotId);
        }

        public PlantDefinition GetDefinition(string plantId)
        {
            return _plantMetadata.ContainsKey(plantId) ? _plantMetadata[plantId] : null;
        }
    }
}
