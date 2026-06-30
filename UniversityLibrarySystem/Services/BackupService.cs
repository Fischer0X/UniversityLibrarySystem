using System;
using System.Collections.Generic;
using System.IO;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Security;
using UniversityLibrarySystem.Validation;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class BackupService
    {
        public List<BackupRecord> GetBackupRecords()
        {
            List<BackupRecord> records = new List<BackupRecord>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT BackupId, BackupPath, FileName, CreatedAt, CreatedBy, Status
FROM BackupRecords
ORDER BY CreatedAt DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        records.Add(new BackupRecord
                        {
                            BackupId = Convert.ToInt32(reader["BackupId"]),
                            BackupPath = reader["BackupPath"].ToString(),
                            FileName = reader["FileName"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                            CreatedBy = reader["CreatedBy"].ToString(),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }

            return records;
        }

        public ValidationResult CreateBackup(string folderPath)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, folderPath, "Backup folder");

            if (!result.IsValid)
                return result;

            if (!Directory.Exists(folderPath))
            {
                result.AddError("Selected folder does not exist.");
                return result;
            }

            string fileName = "ULMS_Backup_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
            string fullPath = Path.Combine(folderPath, fileName);

            try
            {
                using (SqlConnection connection = SqlConnectionFactory.CreateMasterConnection())
                {
                    connection.Open();

                    string sql = @"
BACKUP DATABASE [UniversityLibrarySystemDb]
TO DISK = @BackupPath
WITH INIT, NAME = N'UniversityLibrarySystemDb Full Backup';";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.CommandTimeout = 300;
                        command.Parameters.AddWithValue("@BackupPath", fullPath);
                        command.ExecuteNonQuery();
                    }
                }

                InsertBackupRecord(fullPath, fileName, "Completed");
            }
            catch (Exception ex)
            {
                InsertBackupRecord(fullPath, fileName, "Failed");
                result.AddError("Backup failed: " + ex.Message);
            }

            return result;
        }

        public ValidationResult RestoreBackup(int backupId)
        {
            ValidationResult result = new ValidationResult();

            BackupRecord record = GetBackupRecordById(backupId);

            if (record == null)
            {
                result.AddError("Backup record not found.");
                return result;
            }

            if (!File.Exists(record.BackupPath))
            {
                result.AddError("Backup file does not exist.");
                return result;
            }

            try
            {
                using (SqlConnection connection = SqlConnectionFactory.CreateMasterConnection())
                {
                    connection.Open();

                    string sql = @"
ALTER DATABASE [UniversityLibrarySystemDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

RESTORE DATABASE [UniversityLibrarySystemDb]
FROM DISK = @BackupPath
WITH REPLACE;

ALTER DATABASE [UniversityLibrarySystemDb] SET MULTI_USER;";

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.CommandTimeout = 300;
                        command.Parameters.AddWithValue("@BackupPath", record.BackupPath);
                        command.ExecuteNonQuery();
                    }
                }

                UpdateBackupStatus(backupId, "Restored");
            }
            catch (Exception ex)
            {
                UpdateBackupStatus(backupId, "Restore Failed");
                result.AddError("Restore failed: " + ex.Message);
            }

            return result;
        }

        private void InsertBackupRecord(string fullPath, string fileName, string status)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
INSERT INTO BackupRecords
(BackupPath, FileName, CreatedAt, CreatedBy, Status)
VALUES
(@BackupPath, @FileName, @CreatedAt, @CreatedBy, @Status);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BackupPath", fullPath);
                    command.Parameters.AddWithValue("@FileName", fileName);
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                    command.Parameters.AddWithValue(
                        "@CreatedBy",
                        string.IsNullOrWhiteSpace(AppSession.Username) ? "Unknown" : AppSession.Username
                    );
                    command.Parameters.AddWithValue("@Status", status);

                    command.ExecuteNonQuery();
                }
            }
        }

        private BackupRecord GetBackupRecordById(int backupId)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT BackupId, BackupPath, FileName, CreatedAt, CreatedBy, Status
FROM BackupRecords
WHERE BackupId = @BackupId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BackupId", backupId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        return new BackupRecord
                        {
                            BackupId = Convert.ToInt32(reader["BackupId"]),
                            BackupPath = reader["BackupPath"].ToString(),
                            FileName = reader["FileName"].ToString(),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                            CreatedBy = reader["CreatedBy"].ToString(),
                            Status = reader["Status"].ToString()
                        };
                    }
                }
            }
        }

        private void UpdateBackupStatus(int backupId, string status)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
UPDATE BackupRecords
SET Status = @Status
WHERE BackupId = @BackupId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BackupId", backupId);
                    command.Parameters.AddWithValue("@Status", status);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}