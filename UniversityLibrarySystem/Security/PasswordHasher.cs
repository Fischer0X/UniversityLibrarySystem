using System;
using System.Security.Cryptography;

namespace UniversityLibrarySystem.Security
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256
            ))
            {
                byte[] key = pbkdf2.GetBytes(KeySize);
                return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split('.');

            if (parts.Length != 3)
                return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] storedKey = Convert.FromBase64String(parts[2]);

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256
            ))
            {
                byte[] computedKey = pbkdf2.GetBytes(storedKey.Length);
                return FixedTimeEquals(computedKey, storedKey);
            }
        }

        // Polyfill for CryptographicOperations.FixedTimeEquals for frameworks that don't provide it.
        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null)
                return false;

            int diff = 0;
            int max = Math.Max(a.Length, b.Length);
            for (int i = 0; i < max; i++)
            {
                byte ai = i < a.Length ? a[i] : (byte)0;
                byte bi = i < b.Length ? b[i] : (byte)0;
                diff |= ai ^ bi;
            }
            return diff == 0;
        }
    }
}