using System.Collections.Generic;
using UnityEngine;
using EcoGame.Garden.Application.Managers;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Presentation.Views;

namespace EcoGame.Garden.Presentation.Presenters
{
    /// <summary>
    /// Garden MVP presenter — listens to GardenManager and refreshes the PlotViews.
    /// </summary>
    public class GardenPresenter : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private List<PlotView> _plotViews;

        private void Start()
        {
            if (GardenManager.Instance == null)
            {
                Debug.LogError("[GardenPresenter] GardenManager.Instance is null in Start.");
                return;
            }

            GardenManager.Instance.OnGardenStateUpdated += HandleGardenStateUpdated;
            GardenManager.Instance.OnActionSynced += HandleActionSynced;

            if (GardenManager.Instance.CurrentPlots != null && GardenManager.Instance.CurrentPlots.Count > 0)
            {
                HandleGardenStateUpdated(GardenManager.Instance.CurrentPlots);
            }
        }

        private void OnDestroy()
        {
            if (GardenManager.Instance == null) return;
            GardenManager.Instance.OnGardenStateUpdated -= HandleGardenStateUpdated;
            GardenManager.Instance.OnActionSynced -= HandleActionSynced;
        }

        private void HandleGardenStateUpdated(List<Plot> plots)
        {
            if (_plotViews == null || _plotViews.Count == 0)
            {
                Debug.LogWarning("[GardenPresenter] _plotViews list is empty. Drag Plot GameObjects into the Plot Views list in the Inspector.");
                return;
            }

            foreach (var p in plots)
            {
                var view = _plotViews.Find(v => v.PlotId == p.Id);
                if (view != null) view.Refresh(p);
                else Debug.LogWarning($"[GardenPresenter] No matching PlotView for plot id '{p.Id}'.");
            }
        }

        private void HandleActionSynced(string plotId, string actionType)
        {
            if (actionType == EcoGame.Garden.Domain.Entities.CareActionType.Harvest) return;
            var view = _plotViews.Find(v => v.PlotId == plotId);
            if (view != null) view.PlayCareEffect(actionType);
        }
    }
}
