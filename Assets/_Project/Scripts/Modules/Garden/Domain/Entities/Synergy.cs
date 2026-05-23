using System;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// Synergy effect applied when compatible flowers are placed near each other.
    /// Mirrors backend `Synergy` table. Acts as a buff modifier on care actions.
    /// </summary>
    [Serializable]
    public class Synergy
    {
        public string Id;
        public string Name;
        public int XpPlus;          // Additional XP granted while synergy is active
        public int CooldownMinus;   // Cooldown reduction in seconds while synergy is active

        public Synergy() { }

        public Synergy(string id, string name, int xpPlus, int cooldownMinus)
        {
            Id = id;
            Name = name;
            XpPlus = xpPlus;
            CooldownMinus = cooldownMinus;
        }
    }
}
