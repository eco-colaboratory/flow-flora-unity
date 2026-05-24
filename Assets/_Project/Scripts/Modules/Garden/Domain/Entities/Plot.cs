using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// A single garden plot. Mirrors backend `Plot` table.
    /// The Domain shape keeps the planted flower embedded for UI ease;
    /// the wire-level DTO flattens it to a `PlantedFlowerId` FK reference.
    /// </summary>
    [Serializable]
    public class Plot
    {
        public string Id;
        public string GardenId;
        public int PlotIndex;
        public bool IsOccupied;
        public bool IsPendingSync;
        public PlantedFlower CurrentPlant;

        public Plot() { }

        public Plot(string id, string gardenId, int index)
        {
            Id = id;
            GardenId = gardenId;
            PlotIndex = index;
            IsOccupied = false;
            IsPendingSync = false;
            CurrentPlant = null;
        }

        public void Plant(PlantedFlower flower)
        {
            IsOccupied = true;
            CurrentPlant = flower;
        }

        public void Clear()
        {
            IsOccupied = false;
            CurrentPlant = null;
        }

        public Plot DeepCopy()
        {
            var copy = new Plot(Id, GardenId, PlotIndex);
            copy.IsOccupied = IsOccupied;
            copy.IsPendingSync = IsPendingSync;
            copy.CurrentPlant = CurrentPlant?.DeepCopy();
            return copy;
        }
    }
}
