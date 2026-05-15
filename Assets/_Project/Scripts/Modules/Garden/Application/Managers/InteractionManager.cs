using UnityEngine;

namespace EcoGame.Garden.Application.Managers
{
    public enum InteractionMode 
    {   
        None, 
        Planting, 
        Watering 
    }

    /// <summary>
    /// Manages the current tool or interaction mode selected by the player.
    /// Follows the Singleton pattern for easy access by UI and Scene objects.
    /// </summary>
    public class InteractionManager : MonoBehaviour
    {
        public static InteractionManager Instance { get; private set; }
        
        public InteractionMode CurrentMode { get; private set; } = InteractionMode.None;

        private void Awake()
        {
            if (Instance == null) 
            {
                Instance = this;
            }
            else 
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Called when the user selects the planting tool (e.g., clicks the Grow_Icon).
        /// </summary>
        public void SelectPlantingTool()
        {
            if (CurrentMode == InteractionMode.Planting)
            {
                ResetMode();
            }
            else
            {
                CurrentMode = InteractionMode.Planting;
                Debug.Log("[InteractionManager] Mode set to: Planting. Please click on a plot.");
            }
        }

        /// <summary>
        /// Resets the interaction mode back to default.
        /// </summary>
        public void ResetMode()
        {
            CurrentMode = InteractionMode.None;
            Debug.Log("[InteractionManager] Mode reset to: None.");
        }
    }
}
