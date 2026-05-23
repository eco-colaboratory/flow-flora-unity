using System;

namespace EcoGame.User.Domain.Entities
{
    public enum UserRole
    {
        Player,
        Admin,
        SuperAdmin
    }

    /// <summary>
    /// Player account entity. Mirrors backend `User` table.
    /// Authentication/UI not in scope yet — this is the stub Domain shape needed by FK references.
    /// </summary>
    [Serializable]
    public class User
    {
        public string Id;
        public string Email;
        public string Username;
        public string FirstName;
        public string LastName;
        public UserRole Role;
        public int Currency;
        public int Level;
        public bool IsBanned;

        public User() { }

        public User(string id, string username)
        {
            Id = id;
            Username = username;
            Role = UserRole.Player;
            Currency = 0;
            Level = 1;
            IsBanned = false;
        }
    }
}
