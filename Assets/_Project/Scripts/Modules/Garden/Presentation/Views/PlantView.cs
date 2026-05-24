using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of the plant itself. Handles model swapping per stage
    /// and forwards state to any attached PlantExpBarView for the level / EXP HUD.
    /// </summary>
    public class PlantView : MonoBehaviour
    {
        [Header("Optional HUD")]
        [Tooltip("Optional child EXP bar. Auto-found in children at runtime if not assigned.")]
        [SerializeField] private PlantExpBarView _expBar;

        private PlantedFlower _currentState;
        private GameObject _currentModel;

        private void Awake()
        {
            if (_expBar == null) _expBar = GetComponentInChildren<PlantExpBarView>(true);
        }

        public void UpdateVisuals(PlantedFlower state, GameObject stagePrefab, FlowerTemplate template)
        {
            if (state == null || stagePrefab == null) return;

            if (_currentModel == null || _currentState?.CurrentStage != state.CurrentStage)
            {
                SwapModel(stagePrefab);
            }

            _currentState = state;

            if (_expBar != null) _expBar.Refresh(state, template);
        }

        private void SwapModel(GameObject prefab)
        {
            if (_currentModel != null) Destroy(_currentModel);
            _currentModel = Instantiate(prefab, transform);
            _currentModel.transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one * 0.8f;
        }
    }
}
