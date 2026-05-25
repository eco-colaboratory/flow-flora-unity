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

        private void Awake()
        {
            if (_expBar == null) _expBar = GetComponentInChildren<PlantExpBarView>(true);
        }

        /// <summary>
        /// Refreshes the EXP bar display. Stage model swapping is deferred until
        /// per-stage art assets exist — the plant prefab itself is the visual for all stages at MVP.
        /// </summary>
        public void UpdateVisuals(PlantedFlower state, FlowerTemplate template)
        {
            if (state == null) return;
            _currentState = state;
            if (_expBar != null) _expBar.Refresh(state, template);
        }
    }
}
