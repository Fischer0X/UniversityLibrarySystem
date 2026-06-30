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
    public class CirculationService
    {
        public List<LoanListItem> GetLoans()
        {
            return GetLoanItems(false);
        }

        public List<LoanListItem> GetActiveLoans()
        {
            return GetLoanItems(true);
        }

        private List<LoanListItem> GetLoanItems(bool activeOnly)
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
WHERE (@ActiveOnly = 0 OR l.Status = N'Active')
ORDER BY l.IssueDate DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ActiveOnly", activeOnly ? 1 : 0);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            DateTime dueDate = Convert.ToDateTime(reader["DueDate"]);
                            string status = reader["Status"].ToString();

                            decimal estimatedFine = 0m;

                            if (status == "Active" && DateTime.Today.Date > dueDate.Date)
                            {
                                estimatedFine = (DateTime.Today.Date - dueDate.Date).Days * GetFinePerDay();
                            }

                            loans.Add(new LoanListItem
                            {
                                LoanId = Convert.ToInt32(reader["LoanId"]),
                                MemberId = Convert.ToInt32(reader["MemberId"]),
                                MemberName = reader["MemberName"].ToString(),
                                CopyId = Convert.ToInt32(reader["CopyId"]),
                                BookTitle = reader["BookTitle"].ToString(),
                                Barcode = reader["Barcode"].ToString(),
                                IssueDate = Convert.ToDateTime(reader["IssueDate"]),
                                DueDate = dueDate,
                                ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReturnDate"]),
                                Status = status,
                                EstimatedFine = estimatedFine
                            });
                        }
                    }
                }
            }

            return loans;
        }

        public LoanListItem FindActiveLoanByBarcode(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode))
                return null;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT TOP 1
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
WHERE bc.Barcode = @Barcode AND l.Status = N'Active';";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        DateTime dueDate = Convert.ToDateTime(reader["DueDate"]);

                        decimal estimatedFine = 0m;

                        if (DateTime.Today.Date > dueDate.Date)
                            estimatedFine = (DateTime.Today.Date - dueDate.Date).Days * GetFinePerDay();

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
                            ReturnDate = reader["ReturnDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["ReturnDate"]),
                            Status = reader["Status"].ToString(),
                            EstimatedFine = estimatedFine
                        };
                    }
                }
            }
        }

        public decimal EstimateFine(string barcode, DateTime returnDate)
        {
            LoanListItem loan = FindActiveLoanByBarcode(barcode);

            if (loan == null)
                return 0m;

            if (returnDate.Date <= loan.DueDate.Date)
                return 0m;

            return (returnDate.Date - loan.DueDate.Date).Days * GetFinePerDay();
        }

        public ValidationResult IssueLoan(int memberId, string barcode, int librarianId, DateTime issueDate, DateTime dueDate)
        {
            ValidationResult result = new ValidationResult();

            Guard.Positive(result, memberId, "Member");
            Guard.Required(result, barcode, "Barcode");
            Guard.Positive(result, librarianId, "Librarian");

            if (dueDate.Date <= issueDate.Date)
                result.AddError("Due date must be after issue date.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                SqlTransactionWrapper transaction = new SqlTransactionWrapper(connection);

                try
                {
                    int copyId = GetCopyIdByBarcode(connection, barcode);

                    if (copyId <= 0)
                    {
                        result.AddError("Book copy not found.");
                        return result;
                    }

                    string copyStatus = GetCopyStatus(connection, copyId);

                    if (copyStatus != "Available")
                    {
                        result.AddError("Book copy is not available.");
                        return result;
                    }

                    if (!CanMemberBorrow(connection, memberId))
                    {
                        result.AddError("Member is not eligible to borrow more books.");
                        return result;
                    }

                    string insertLoanSql = @"
INSERT INTO Loans
(MemberId, CopyId, LibrarianId, IssueDate, DueDate, ReturnDate, Status)
VALUES
(@MemberId, @CopyId, @LibrarianId, @IssueDate, @DueDate, NULL, N'Active');";

                    using (SqlCommand command = new SqlCommand(insertLoanSql, connection))
                    {
                        command.Parameters.AddWithValue("@MemberId", memberId);
                        command.Parameters.AddWithValue("@CopyId", copyId);
                        command.Parameters.AddWithValue("@LibrarianId", librarianId);
                        command.Parameters.AddWithValue("@IssueDate", issueDate.Date);
                        command.Parameters.AddWithValue("@DueDate", dueDate.Date);
                        command.ExecuteNonQuery();
                    }

                    string updateCopySql = "UPDATE BookCopies SET Status = N'Borrowed' WHERE CopyId = @CopyId;";

                    using (SqlCommand command = new SqlCommand(updateCopySql, connection))
                    {
                        command.Parameters.AddWithValue("@CopyId", copyId);
                        command.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    result.AddError(ex.Message);
                    return result;
                }
            }

            return result;
        }

        public ValidationResult ReturnBook(string barcode, DateTime returnDate)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, barcode, "Barcode");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                LoanListItem loan = FindActiveLoanByBarcode(barcode);

                if (loan == null)
                {
                    result.AddError("No active loan found for this copy.");
                    return result;
                }

                decimal fineAmount = EstimateFine(barcode, returnDate);

                string updateLoanSql = @"
UPDATE Loans
SET ReturnDate = @ReturnDate,
    Status = N'Returned'
WHERE LoanId = @LoanId;";

                using (SqlCommand command = new SqlCommand(updateLoanSql, connection))
                {
                    command.Parameters.AddWithValue("@LoanId", loan.LoanId);
                    command.Parameters.AddWithValue("@ReturnDate", returnDate.Date);
                    command.ExecuteNonQuery();
                }

                string updateCopySql = "UPDATE BookCopies SET Status = N'Available' WHERE CopyId = @CopyId;";

                using (SqlCommand command = new SqlCommand(updateCopySql, connection))
                {
                    command.Parameters.AddWithValue("@CopyId", loan.CopyId);
                    command.ExecuteNonQuery();
                }

                if (fineAmount > 0)
                {
                    string insertFineSql = @"
INSERT INTO Fines
(LoanId, Amount, Status, PaidAt)
VALUES
(@LoanId, @Amount, N'Unpaid', NULL);";

                    using (SqlCommand command = new SqlCommand(insertFineSql, connection))
                    {
                        command.Parameters.AddWithValue("@LoanId", loan.LoanId);
                        command.Parameters.AddWithValue("@Amount", fineAmount);
                        command.ExecuteNonQuery();
                    }
                }
            }

            return result;
        }

        private int GetCopyIdByBarcode(SqlConnection connection, string barcode)
        {
            string sql = "SELECT CopyId FROM BookCopies WHERE Barcode = @Barcode;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Barcode", barcode.Trim());

                object value = command.ExecuteScalar();

                if (value == null || value == DBNull.Value)
                    return 0;

                return Convert.ToInt32(value);
            }
        }

        private string GetCopyStatus(SqlConnection connection, int copyId)
        {
            string sql = "SELECT Status FROM BookCopies WHERE CopyId = @CopyId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@CopyId", copyId);

                object value = command.ExecuteScalar();

                if (value == null || value == DBNull.Value)
                    return string.Empty;

                return value.ToString();
            }
        }

        private bool CanMemberBorrow(SqlConnection connection, int memberId)
        {
            string sql = @"
SELECT 
    m.Status,
    m.BorrowingLimit,
    (
        SELECT COUNT(*)
        FROM Loans l
        WHERE l.MemberId = m.MemberId AND l.Status = N'Active'
    ) AS ActiveLoans
FROM Members m
WHERE m.MemberId = @MemberId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@MemberId", memberId);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return false;

                    string status = reader["Status"].ToString();
                    int limit = Convert.ToInt32(reader["BorrowingLimit"]);
                    int activeLoans = Convert.ToInt32(reader["ActiveLoans"]);

                    return status == "Active" && activeLoans < limit;
                }
            }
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

    internal class SqlTransactionWrapper
    {
        public SqlTransactionWrapper(SqlConnection connection)
        {
        }
    }
}