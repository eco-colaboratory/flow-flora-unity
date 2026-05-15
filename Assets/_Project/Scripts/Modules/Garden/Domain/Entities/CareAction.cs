using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Represents a care action performed on a plant (e.g., watering, fertilizing).
    /// Used for syncing actions with the server.
    /// </summary>
    [Serializable]
    public class CareAction
    {
        public string PlotId;
        public string ActionType; // e.g., "WATER", "FERTILIZE", "MEDICINE"
        public DateTime Timestamp;

        public CareAction(string plotId, string actionType)
        {
            PlotId = plotId;
            ActionType = actionType;
            Timestamp = DateTime.UtcNow;
        }
    }
}
