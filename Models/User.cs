using System;
using WarehouseManagementSystem.Enums;

namespace WarehouseManagementSystem.Models
{
    [Serializable]
    public sealed class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }

        public User()
        {
        }

        public User(int id, string username, string password, string fullName, UserRole role)
        {
            Id = id;
            Username = username;
            Password = password;
            FullName = fullName;
            Role = role;
        }

        public override string ToString()
        {
            string roleText = Role == UserRole.Admin ? "Admin" : "Emploee";
            return $"[{Id}] {FullName} ({Username}) - {roleText}";
        }
    }
}