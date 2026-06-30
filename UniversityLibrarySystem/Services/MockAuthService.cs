using System;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Security;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class MockAuthService : IAuthService
    {
        public bool Login(string username, string password, out UserRole role, out string errorMessage)
        {
            role = UserRole.Member;
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(username))
            {
                errorMessage = "Username is required.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                errorMessage = "Password is required.";
                return false;
            }

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT TOP 1 UserId, Username, PasswordHash, Role, IsActive
FROM Users
WHERE LOWER(Username) = LOWER(@Username);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username.Trim());

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            errorMessage = "Invalid username or password.";
                            return false;
                        }

                        int userId = Convert.ToInt32(reader["UserId"]);
                        string dbUsername = reader["Username"].ToString();
                        string passwordHash = reader["PasswordHash"].ToString();
                        string roleText = reader["Role"].ToString();
                        bool isActive = Convert.ToBoolean(reader["IsActive"]);

                        if (!isActive)
                        {
                            errorMessage = "This user account is inactive.";
                            return false;
                        }

                        bool passwordValid = PasswordHasher.VerifyPassword(password, passwordHash);

                        if (!passwordValid)
                        {
                            errorMessage = "Invalid username or password.";
                            return false;
                        }

                        UserRole parsedRole;

                        if (!Enum.TryParse(roleText, out parsedRole))
                        {
                            errorMessage = "Invalid user role.";
                            return false;
                        }

                        role = parsedRole;

                        AppSession.Start(userId, dbUsername, parsedRole);

                        return true;
                    }
                }
            }
        }
    }
}