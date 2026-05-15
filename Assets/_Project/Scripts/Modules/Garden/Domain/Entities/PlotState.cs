using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Entity representing the state of a single garden plot.
    /// Follows SOLID principles by having a single responsibility: holding plot state.
    /// </summary>
    [Serializable]
    public class PlotState
    {
        public string Id;                // Unique ID of the plot
        public int PlotIndex;            // Grid index position
        public bool IsOccupied;          // Whether the plot currently has a plant
        public PlantState CurrentPlant;  // The plant instance (Null if IsOccupied is false)

        public PlotState(string id, int index)
        {
            Id = id;
            PlotIndex = index;
            IsOccupied = false;
            CurrentPlant = null;
        }

        public void Plant(string plantId)
        {
            IsOccupied = true;
            CurrentPlant = new PlantState(plantId);
        }

        public void Clear()
        {
            IsOccupied = false;
            CurrentPlant = null;
        }
    }
}
