using System;
using System.Collections.Generic;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models.ViewModels;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class DashboardService
    {
        public int GetTotalBooks()
        {
            return ExecuteCount("SELECT COUNT(*) FROM Books;");
        }

        public int GetAvailableCopies()
        {
            return ExecuteCount("SELECT COUNT(*) FROM BookCopies WHERE Status = N'Available';");
        }

        public int GetActiveLoans()
        {
            return ExecuteCount("SELECT COUNT(*) FROM Loans WHERE Status = N'Active';");
        }

        public int GetOverdueLoans()
        {
            return ExecuteCount(@"
SELECT COUNT(*)
FROM Loans
WHERE Status = N'Active'
AND DueDate < CAST(GETDATE() AS DATE);");
        }

        public List<LoanListItem> GetRecentLoans()
        {
            List<LoanListItem> loans = new List<LoanListItem>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT TOP 10
    l.LoanId,
    l.MemberId,
    m.FullName AS MemberName,
    l.CopyId,
    b.Title AS BookTitle,
    bc.Barcode,
    l.IssueDate,
    l.DueDate,
    l.ReturnDate,
    l.Status
FROM Loans l
INNER JOIN Members m ON l.MemberId = m.MemberId
INNER JOIN BookCopies bc ON l.CopyId = bc.CopyId
INNER JOIN Books b ON bc.BookId = b.BookId
ORDER BY l.IssueDate DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loans.Add(CreateLoanListItem(reader));
                    }
                }
            }

            return loans;
        }

        public List<LoanListItem> GetOverdueLoanItems()
        {
            List<LoanListItem> loans = new List<LoanListItem>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    l.LoanId,
    l.MemberId,
    m.FullName AS MemberName,
    l.CopyId,
    b.Title AS BookTitle,
    bc.Barcode,
    l.IssueDate,
    l.DueDate,
    l.ReturnDate,
    l.Status
FROM Loans l
INNER JOIN Members m ON l.MemberId = m.MemberId
INNER JOIN BookCopies bc ON l.CopyId = bc.CopyId
INNER JOIN Books b ON bc.BookId = b.BookId
WHERE l.Status = N'Active'
AND l.DueDate < CAST(GETDATE() AS DATE)
ORDER BY l.DueDate ASC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        loans.Add(CreateLoanListItem(reader));
                    }
                }
            }

            return loans;
        }

        private int ExecuteCount(string sql)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    object value = command.ExecuteScalar();

                    if (value == null || value == DBNull.Value)
                        return 0;

                    return Convert.ToInt32(value);
                }
            }
        }

        private LoanListItem CreateLoanListItem(SqlDataReader reader)
        {
            DateTime dueDate = Convert.ToDateTime(reader["DueDate"]);
            string status = reader["Status"].ToString();

            decimal estimatedFine = 0m;

            if (status == "Active" && DateTime.Today.Date > dueDate.Date)
            {
                estimatedFine = (DateTime.Today.Date - dueDate.Date).Days * GetFinePerDay();
            }

            return new LoanListItem
            {
                LoanId = Convert.ToInt32(reader["LoanId"]),
                MemberId = Convert.ToInt32(reader["MemberId"]),
                MemberName = reader["MemberName"].ToString(),
                CopyId = Convert.ToInt32(reader["CopyId"]),
                BookTitle = reader["BookTitle"].ToString(),
                Barcode = reader["Barcode"].ToString(),
                IssueDate = Convert.ToDateTime(reader["IssueDate"]),
                DueDate = dueDate,
                ReturnDate = reader["ReturnDate"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(reader["ReturnDate"]),
                Status = status,
                EstimatedFine = estimatedFine
            };
        }

        private decimal GetFinePerDay()
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = "SELECT TOP 1 FinePerDay FROM AppSettings ORDER BY SettingsId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    object value = command.ExecuteScalar();

                    if (value == null || value == DBNull.Value)
                        return 1.00m;

                    return Convert.ToDecimal(value);
                }
            }
        }
    }
}