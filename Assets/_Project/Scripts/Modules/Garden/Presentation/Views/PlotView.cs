using UnityEngine;
using EcoGame.Garden.Domain.Entities;

namespace EcoGame.Garden.Presentation.Views
{
    /// <summary>
    /// Visual representation of a garden plot.
    /// Handles visual states like empty, occupied, dry, or wet soil.
    /// </summary>
    public class PlotView : MonoBehaviour
    {
        [Header("Identification")]
        [SerializeField] private string _plotId; // Unique ID from the database
        
        [Header("Visual Elements")]
        [SerializeField] private Renderer _soilRenderer;
        [SerializeField] private Color _dryColor = Color.grey;
        [SerializeField] private Color _wetColor = new Color(0.4f, 0.2f, 0.1f); // Dark brown

        public string PlotId => _plotId;

        /// <summary>
        /// Updates the visual state based on plot data.
        /// </summary>
        public void Refresh(PlotState state)
        {
            if (state == null) return;

            // Update soil color based on last watered time (simplified)
            bool isWet = (System.DateTime.Now - (state.CurrentPlant?.LastWateredAt ?? System.DateTime.MinValue)).TotalMinutes < 30;
            _soilRenderer.material.color = isWet ? _wetColor : _dryColor;

            // TODO: Manage the PlantView child component
        }

        public void PlayCareEffect(string actionType)
        {
            Debug.Log($"[PlotView] Playing {actionType} effect on plot {_plotId}");
            // TODO: Play particles or animations
        }
    }
}
