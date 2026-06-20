using System;

namespace FAMS.Models
{
    public static class UserRole
    {
        public const string Admin = "Admin";
        public const string Accountant = "Accountant";
        public const string Manager = "Manager";
    }

    public class User
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public int FailedLoginAttempts { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? LastLoginDate { get; set; }

        public User() { IsActive = true; CreatedDate = DateTime.Now; }
        public User(string name, string email, string passwordHash, string role)
        {
            Name = name; Email = email; PasswordHash = passwordHash; Role = role;
            IsActive = true; CreatedDate = DateTime.Now;
        }
    }
}
