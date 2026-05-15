using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Entity representing the current state of a planted flower.
    /// Manages plant-specific data and growth progress.
    /// </summary>
    [Serializable]
    public class PlantState
    {
        public string PlantId;           // ID of the plant type (from PlantDefinitions)
        public int CurrentXp;            // Current XP of the plant
        public int CurrentStage;         // Current growth stage (1-7)
        public DateTime PlantedAt;       // Time when the seed was planted
        public DateTime LastWateredAt;   // Last time the plant was watered
        public DateTime LastFertilizedAt;// Last time the plant was fertilized

        public PlantState(string plantId)
        {
            PlantId = plantId;
            CurrentXp = 0;
            CurrentStage = 1;
            PlantedAt = DateTime.Now;
            LastWateredAt = DateTime.MinValue;
            LastFertilizedAt = DateTime.MinValue;
        }
    }
}
