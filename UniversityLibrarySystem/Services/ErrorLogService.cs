using System;
using System.Collections.Generic;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Security;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class ErrorLogService
    {
        public void Log(Exception exception, string source)
        {
            if (exception == null)
                return;

            try
            {
                using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
                {
                    connection.Open();

                    string sql = @"
INSERT INTO ErrorLogs
(Source, Message, StackTrace, UserName, CreatedAt)
VALUES
(@Source, @Message, @StackTrace, @UserName, @CreatedAt);";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@Source", string.IsNullOrWhiteSpace(source) ? "Unknown" : source);
                        command.Parameters.AddWithValue("@Message", exception.Message ?? string.Empty);
                        command.Parameters.AddWithValue("@StackTrace", exception.StackTrace ?? string.Empty);
                        command.Parameters.AddWithValue(
                            "@UserName",
                            string.IsNullOrWhiteSpace(AppSession.Username) ? "Unknown" : AppSession.Username
                        );
                        command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // لا نرمي استثناء جديد إذا فشل تسجيل الخطأ
            }
        }

        public List<ErrorLog> GetRecentErrors()
        {
            List<ErrorLog> errors = new List<ErrorLog>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT TOP 100
    ErrorLogId,
    Source,
    Message,
    StackTrace,
    UserName,
    CreatedAt
FROM ErrorLogs
ORDER BY CreatedAt DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        errors.Add(new ErrorLog
                        {
                            ErrorLogId = Convert.ToInt32(reader["ErrorLogId"]),
                            Source = reader["Source"].ToString(),
                            Message = reader["Message"].ToString(),
                            StackTrace = reader["StackTrace"] == DBNull.Value ? string.Empty : reader["StackTrace"].ToString(),
                            UserName = reader["UserName"] == DBNull.Value ? string.Empty : reader["UserName"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }

            return errors;
        }
    }
}