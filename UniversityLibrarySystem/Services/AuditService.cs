using System;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Security;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;

namespace UniversityLibrarySystem.Services
{
    public class AuditService
    {
        public void Log(string action, string entityName, int entityId)
        {
            try
            {
                using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
                {
                    connection.Open();

                    string sql = @"
INSERT INTO AuditLogs
(UserId, Action, EntityName, EntityId, CreatedAt)
VALUES
(@UserId, @Action, @EntityName, @EntityId, @CreatedAt);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@UserId", AppSession.UserId <= 0 ? 1 : AppSession.UserId);
                        command.Parameters.AddWithValue("@Action", action ?? string.Empty);
                        command.Parameters.AddWithValue("@EntityName", entityName ?? string.Empty);
                        command.Parameters.AddWithValue("@EntityId", entityId);
                        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // لا نوقف النظام إذا فشل تسجيل التدقيق
            }
        }
    }
}