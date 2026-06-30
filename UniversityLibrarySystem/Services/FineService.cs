using System;
using System.Collections.Generic;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models.ViewModels;
using UniversityLibrarySystem.Validation;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class FineService
    {
        public List<FineListItem> GetFines()
        {
            List<FineListItem> fines = new List<FineListItem>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    f.FineId,
    f.LoanId,
    m.FullName AS MemberName,
    b.Title AS BookTitle,
    f.Amount,
    f.Status
FROM Fines f
INNER JOIN Loans l ON f.LoanId = l.LoanId
INNER JOIN Members m ON l.MemberId = m.MemberId
INNER JOIN BookCopies bc ON l.CopyId = bc.CopyId
INNER JOIN Books b ON bc.BookId = b.BookId
ORDER BY f.FineId DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        fines.Add(new FineListItem
                        {
                            FineId = Convert.ToInt32(reader["FineId"]),
                            LoanId = Convert.ToInt32(reader["LoanId"]),
                            MemberName = reader["MemberName"].ToString(),
                            BookTitle = reader["BookTitle"].ToString(),
                            Amount = Convert.ToDecimal(reader["Amount"]),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }

            return fines;
        }

        public ValidationResult MarkAsPaid(int fineId)
        {
            return UpdateFineStatus(fineId, "Paid", true);
        }

        public ValidationResult WaiveFine(int fineId)
        {
            return UpdateFineStatus(fineId, "Waived", false);
        }

        private ValidationResult UpdateFineStatus(int fineId, string status, bool setPaidAt)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql;

                if (setPaidAt)
                {
                    sql = @"
UPDATE Fines
SET Status = @Status,
    PaidAt = SYSDATETIME()
WHERE FineId = @FineId;";
                }
                else
                {
                    sql = @"
UPDATE Fines
SET Status = @Status,
    PaidAt = NULL
WHERE FineId = @FineId;";
                }

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FineId", fineId);
                    command.Parameters.AddWithValue("@Status", status);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Fine not found.");
                }
            }

            return result;
        }
    }
}