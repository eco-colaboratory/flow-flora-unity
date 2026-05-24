using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using EcoGame.Garden.Domain.Entities;
using EcoGame.Garden.Application.Managers;
using EcoGame.Garden.Presentation.Views;

namespace EcoGame.Garden.Presentation.Interaction
{
    /// <summary>
    /// Detects swipes across plots and batches CareActions for sync.
    /// `currentActionType` must be one of `CareActionType` constants;
    /// `consumableItemId` is the Item.Id used as the action's reference (e.g., item_water).
    /// </summary>
    public class SwipeInteractionHandler : MonoBehaviour
    {
        [Header("Tool Setup")]
        [Tooltip("Care action type. Use CareActionType constants (WATER / FERTILIZE / PESTICIDE).")]
        public string currentActionType = CareActionType.Water;

        [Tooltip("Item.Id of the consumable backing this tool (e.g., item_water).")]
        public string consumableItemId = "item_water";

        [Tooltip("Layer mask for the plots to optimize raycasting.")]
        public LayerMask plotLayer;

        [Header("References")]
        [SerializeField] private Camera _mainCamera;

        private bool _isSwiping;
        private readonly HashSet<PlotView> _affectedPlots = new HashSet<PlotView>();

        private void Awake()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
        }

        private void Update()
        {
            HandleInput();
            if (_isSwiping) DetectPlotUnderPointer();
        }

        private void HandleInput()
        {
            var mouse = Mouse.current;
            if (mouse == null) return;

            if (mouse.leftButton.wasPressedThisFrame) StartSwipe();
            else if (mouse.leftButton.wasReleasedThisFrame) EndSwipe();
        }

        private void StartSwipe()
        {
            _isSwiping = true;
            _affectedPlots.Clear();
        }

        private void EndSwipe()
        {
            if (!_isSwiping) return;
            _isSwiping = false;
            if (_affectedPlots.Count > 0) SendBatchActions();
        }

        private void DetectPlotUnderPointer()
        {
            var pointerPosition = Mouse.current.position.ReadValue();
            Ray ray = _mainCamera.ScreenPointToRay(pointerPosition);

            if (Physics.Raycast(ray, out RaycastHit hit, 100f, plotLayer))
            {
                if (hit.collider.TryGetComponent<PlotView>(out var plotView))
                {
                    if (_affectedPlots.Add(plotView))
                    {
                        plotView.PlayCareEffect(currentActionType);
                    }
                }
            }
        }

        private void SendBatchActions()
        {
            if (_affectedPlots.Count == 0) return;

            if (InteractionManager.Instance != null &&
                InteractionManager.Instance.CurrentMode == InteractionMode.Harvesting)
            {
                if (GardenManager.Instance != null)
                    foreach (var plotView in _affectedPlots)
                        GardenManager.Instance.OptimisticHarvest(plotView.PlotId);
                else
                    Debug.LogWarning("[SwipeInteractionHandler] GardenManager.Instance not found.");
                return;
            }

            var actions = new List<CareAction>();
            foreach (var plotView in _affectedPlots)
            {
                actions.Add(new CareAction(plotView.PlotId, currentActionType, consumableItemId));
            }

            if (GardenManager.Instance != null) GardenManager.Instance.SyncActions(actions);
            else Debug.LogWarning("[SwipeInteractionHandler] GardenManager.Instance not found.");
        }
    }
}
