using System;

namespace UniversityLibrarySystem.Security
{
    public static class AppSession
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static UserRole Role { get; private set; }
        public static DateTime LoginTime { get; private set; }

        public static bool IsAuthenticated => !string.IsNullOrWhiteSpace(Username);

        public static void Start(int userId, string username, UserRole role)
        {
            UserId = userId;
            Username = username;
            Role = role;
            LoginTime = DateTime.Now;
        }

        public static void End()
        {
            UserId = 0;
            Username = string.Empty;
            Role = UserRole.Member;
            LoginTime = DateTime.MinValue;
        }

        public static bool IsAdmin()
        {
            return Role == UserRole.Administrator;
        }

        public static bool IsLibrarianOrAdmin()
        {
            return Role == UserRole.Administrator || Role == UserRole.Librarian;
        }
    }
}