using System;
using System.Collections.Generic;

namespace EcoGame.Garden.Domain.Entities
{
    /// <summary>
    /// A user's garden. Mirrors backend `UserGarden` table.
    /// One user can own multiple gardens; current gameplay uses a single default garden per user.
    /// </summary>
    [Serializable]
    public class UserGarden
    {
        public string Id;
        public string UserId;
        public string GardenName;
        public List<Plot> Plots;

        public UserGarden()
        {
            Plots = new List<Plot>();
        }

        public UserGarden(string id, string userId, string gardenName)
        {
            Id = id;
            UserId = userId;
            GardenName = gardenName;
            Plots = new List<Plot>();
        }
    }
}
