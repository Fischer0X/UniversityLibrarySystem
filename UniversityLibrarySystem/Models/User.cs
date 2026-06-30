using System;
using UniversityLibrarySystem.Security;

namespace UniversityLibrarySystem.Models
{
    public class User
    {
        public int UserId { get; set; }

        public string Username { get; set; }

        public string PasswordHash { get; set; }

        public UserRole Role { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAt { get; set; }

        public User()
        {
            Username = string.Empty;
            PasswordHash = string.Empty;
            Role = UserRole.Member;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }

        public bool HasPermission(UserRole requiredRole)
        {
            if (!IsActive)
                return false;

            if (Role == UserRole.Administrator)
                return true;

            return Role == requiredRole;
        }
    }
}