using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// A live flower instance owned by a user and rooted in a plot.
    /// Mirrors backend `PlantedFlower` table — promoted from the legacy embedded
    /// `PlantState` to a top-level entity with its own identity.
    /// </summary>
    [Serializable]
    public class PlantedFlower
    {
        public string Id;
        public string FlowerTemplateId;
        public string UserId;
        public int CurrentXp;
        public int CurrentStage;
        public DateTime PlantedAt;
        public DateTime LastWateredAt;
        public DateTime LastFertilizedAt;

        public PlantedFlower() { }

        public PlantedFlower(string flowerTemplateId, string userId)
        {
            Id = Guid.NewGuid().ToString();
            FlowerTemplateId = flowerTemplateId;
            UserId = userId;
            CurrentXp = 0;
            CurrentStage = 1;
            PlantedAt = DateTime.UtcNow;
            LastWateredAt = DateTime.MinValue;
            LastFertilizedAt = DateTime.MinValue;
        }

        public PlantedFlower DeepCopy() => new PlantedFlower
        {
            Id = Id,
            FlowerTemplateId = FlowerTemplateId,
            UserId = UserId,
            CurrentXp = CurrentXp,
            CurrentStage = CurrentStage,
            PlantedAt = PlantedAt,
            LastWateredAt = LastWateredAt,
            LastFertilizedAt = LastFertilizedAt
        };
    }
}
