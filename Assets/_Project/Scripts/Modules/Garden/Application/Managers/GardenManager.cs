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

            // Register effects for specific items
            InventoryManager.Instance.RegisterItemEffect("seed_rose", (id) => StartPlantingFlow("rose"));
            InventoryManager.Instance.RegisterItemEffect("seed_sunflower", (id) => StartPlantingFlow("sunflower"));
            InventoryManager.Instance.RegisterItemEffect("fert_basic", (id) => ApplyGlobalFertilizer(10));
            InventoryManager.Instance.RegisterItemEffect("fert_premium", (id) => ApplyGlobalFertilizer(50));
        }

        private void StartPlantingFlow(string plantType)
        {
            Debug.Log($"[GardenManager] UI should now enter Planting Mode for: {plantType}");
            // In a real implementation, this would update the UI state to allow clicking a plot to plant
        }

        private void ApplyGlobalFertilizer(int xp)
        {
            Debug.Log($"[GardenManager] Applying {xp} XP to all plants (Global Fertilizer Effect)");
            // Simulated effect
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

        public PlantDefinition GetDefinition(string plantId)
        {
            return _plantMetadata.ContainsKey(plantId) ? _plantMetadata[plantId] : null;
        }
    }
}
