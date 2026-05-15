using System;
using System.Collections.Generic;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Master data definition for a plant species.
    /// Used for game balancing and configuration.
    /// </summary>
    [Serializable]
    public class PlantDefinition
    {
        public string Id;
        public string Name;
        public List<StageDefinition> Stages;
        public int WateringXp = 10;
        public int FertilizingXp = 20;
        public float WateringCooldown = 300f; // in seconds
        public float FertilizingCooldown = 600f; // in seconds

        public PlantDefinition()
        {
            Stages = new List<StageDefinition>();
        }
    }

    /// <summary>
    /// Definition for a specific growth stage of a plant.
    /// </summary>
    [Serializable]
    public class StageDefinition
    {
        public int Level;
        public int XpRequired;
        public string ModelKey; // Identifier for dynamic loading of the model/prefab
    }
}
