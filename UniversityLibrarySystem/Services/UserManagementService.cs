using System;
using System.Collections.Generic;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Security;
using UniversityLibrarySystem.Validation;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class UserManagementService
    {
        public List<User> GetUsers()
        {
            List<User> users = new List<User>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT UserId, Username, PasswordHash, Role, IsActive, CreatedAt
FROM Users
ORDER BY Username;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        UserRole role;

                        if (!Enum.TryParse(reader["Role"].ToString(), out role))
                            role = UserRole.Member;

                        users.Add(new User
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            Username = reader["Username"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            Role = role,
                            IsActive = Convert.ToBoolean(reader["IsActive"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }

            return users;
        }

        public ValidationResult CreateUser(string username, string password, UserRole role, bool isActive)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, username, "Username");
            Guard.Required(result, password, "Password");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (UsernameExists(connection, username, 0))
                {
                    result.AddError("Username already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO Users
(Username, PasswordHash, Role, IsActive, CreatedAt)
VALUES
(@Username, @PasswordHash, @Role, @IsActive, @CreatedAt);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Username", username.Trim());
                    command.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(password));
                    command.Parameters.AddWithValue("@Role", role.ToString());
                    command.Parameters.AddWithValue("@IsActive", isActive);
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateUser(int userId, string username, string newPassword, UserRole role, bool isActive)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, username, "Username");

            if (userId <= 0)
                result.AddError("Invalid user.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (UsernameExists(connection, username, userId))
                {
                    result.AddError("Another user with the same username already exists.");
                    return result;
                }

                string sql;

                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    sql = @"
UPDATE Users
SET Username = @Username,
    Role = @Role,
    IsActive = @IsActive
WHERE UserId = @UserId;";
                }
                else
                {
                    sql = @"
UPDATE Users
SET Username = @Username,
    PasswordHash = @PasswordHash,
    Role = @Role,
    IsActive = @IsActive
WHERE UserId = @UserId;";
                }

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Username", username.Trim());
                    command.Parameters.AddWithValue("@Role", role.ToString());
                    command.Parameters.AddWithValue("@IsActive", isActive);

                    if (!string.IsNullOrWhiteSpace(newPassword))
                    {
                        command.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(newPassword));
                    }

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult DeactivateUser(int userId)
        {
            ValidationResult result = new ValidationResult();

            if (userId == AppSession.UserId)
            {
                result.AddError("You cannot deactivate your own account while logged in.");
                return result;
            }

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = "UPDATE Users SET IsActive = 0 WHERE UserId = @UserId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", userId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("User not found.");
                }
            }

            return result;
        }

        private bool UsernameExists(SqlConnection connection, string username, int currentUserId)
        {
            string sql = @"
SELECT COUNT(*)
FROM Users
WHERE LOWER(Username) = LOWER(@Username)
AND UserId <> @CurrentUserId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username.Trim());
                command.Parameters.AddWithValue("@CurrentUserId", currentUserId);

                int count = Convert.ToInt32(command.ExecuteScalar());

                return count > 0;
            }
        }
    }
}