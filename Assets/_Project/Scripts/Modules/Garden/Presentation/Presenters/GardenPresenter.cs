using System.Collections.Generic;
using UnityEngine;
using EcoGame.Garden.Application.Managers;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Presentation.Views;

namespace EcoGame.Garden.Presentation.Presenters
{
    /// <summary>
    /// Presenter for the Garden module.
    /// Bridges the gap between Application Managers and Presentation Views.
    /// Follows the MVP (Model-View-Presenter) pattern.
    /// </summary>
    public class GardenPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<PlotView> _plotViews;

        private void Awake()
        {
            Debug.Log($"[GardenPresenter] Awake() called on GameObject '{gameObject.name}' (Active: {gameObject.activeInHierarchy}, Enabled: {enabled})");
        }

        private void Start()
        {
            Debug.Log($"[GardenPresenter] Start() called on GameObject '{gameObject.name}'. Initial plot views count: {(_plotViews != null ? _plotViews.Count : 0)}");
            
            if (GardenManager.Instance != null)
            {
                Debug.Log("[GardenPresenter] Registering to GardenManager events.");
                // Register to the events in Start to guarantee GardenManager.Instance is initialized in Awake
                GardenManager.Instance.OnGardenStateUpdated += HandleGardenStateUpdated;
                GardenManager.Instance.OnActionSynced += HandleActionSynced;

                // Sync current state immediately in case it loaded before Start
                if (GardenManager.Instance.CurrentPlots != null && GardenManager.Instance.CurrentPlots.Count > 0)
                {
                    Debug.Log($"[GardenPresenter] Found {GardenManager.Instance.CurrentPlots.Count} pre-loaded plots. Syncing immediately.");
                    HandleGardenStateUpdated(GardenManager.Instance.CurrentPlots);
                }
            }
            else
            {
                Debug.LogError("[GardenPresenter] CRITICAL: GardenManager.Instance is null in Start!");
            }
        }

        private void OnDestroy()
        {
            Debug.Log("[GardenPresenter] OnDestroy() called.");
            if (GardenManager.Instance != null)
            {
                GardenManager.Instance.OnGardenStateUpdated -= HandleGardenStateUpdated;
                GardenManager.Instance.OnActionSynced -= HandleActionSynced;
            }
        }

        private void HandleGardenStateUpdated(List<PlotState> plots)
        {
            int stateCount = plots != null ? plots.Count : 0;
            int viewCount = _plotViews != null ? _plotViews.Count : 0;
            Debug.Log($"[GardenPresenter] HandleGardenStateUpdated: Updating {viewCount} plot views with {stateCount} fresh plot states.");
            
            if (_plotViews == null || _plotViews.Count == 0)
            {
                Debug.LogWarning("[GardenPresenter] WARNING: _plotViews list is empty! Visuals cannot be updated. Please drag Plot GameObjects into the Plot Views list in the inspector!");
                return;
            }

            foreach (var state in plots)
            {
                var view = _plotViews.Find(v => v.PlotId == state.Id);
                if (view != null)
                {
                    Debug.Log($"[GardenPresenter] Found matching view for plot '{state.Id}'. Calling Refresh.");
                    view.Refresh(state);
                }
                else
                {
                    Debug.LogWarning($"[GardenPresenter] WARNING: No matching PlotView found for plot state ID '{state.Id}'! Registered PlotView IDs: {string.Join(", ", _plotViews.ConvertAll(v => v.PlotId))}");
                }
            }
        }

        private void HandleActionSynced(string plotId, string actionType)
        {
            Debug.Log($"[GardenPresenter] Action {actionType} confirmed by server for plot {plotId}.");
            
            var view = _plotViews.Find(v => v.PlotId == plotId);
            if (view != null)
            {
                view.PlayCareEffect(actionType);
            }

            // Deduct seed only after the server/mock service confirms the PLANT action successfully
            if (actionType.StartsWith("PLANT:"))
            {
                string seedId = actionType.Substring("PLANT:".Length);
                if (EcoGame.Inventory.Application.Managers.InventoryManager.Instance != null)
                {
                    _ = EcoGame.Inventory.Application.Managers.InventoryManager.Instance.UseItem(seedId, 1);
                    Debug.Log($"[GardenPresenter] Deducted 1 seed '{seedId}' from Inventory after server action sync confirmation.");
                }
            }
        }
    }
}
