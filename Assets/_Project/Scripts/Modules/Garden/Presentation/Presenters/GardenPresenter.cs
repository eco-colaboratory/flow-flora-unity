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

        private void OnEnable()
        {
            if (GardenManager.Instance != null)
            {
                GardenManager.Instance.OnGardenStateUpdated += HandleGardenStateUpdated;
                GardenManager.Instance.OnActionSynced += HandleActionSynced;
            }
        }

        private void OnDisable()
        {
            if (GardenManager.Instance != null)
            {
                GardenManager.Instance.OnGardenStateUpdated -= HandleGardenStateUpdated;
                GardenManager.Instance.OnActionSynced -= HandleActionSynced;
            }
        }

        private void HandleGardenStateUpdated(List<PlotState> plots)
        {
            Debug.Log($"[GardenPresenter] Updating {_plotViews.Count} plot views with fresh data.");
            
            foreach (var state in plots)
            {
                var view = _plotViews.Find(v => v.PlotId == state.Id);
                if (view != null)
                {
                    view.Refresh(state);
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
        }
    }
}
