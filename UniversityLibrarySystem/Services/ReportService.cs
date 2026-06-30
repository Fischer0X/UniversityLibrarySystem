using System;
using System.Data;
using UniversityLibrarySystem.Data;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class ReportService
    {
        public DataTable GenerateReport(string reportType, DateTime fromDate, DateTime toDate)
        {
            if (string.IsNullOrWhiteSpace(reportType))
                return new DataTable();

            string type = reportType.Trim().ToLower();

            if (type == "inventory report")
                return InventoryReport();

            if (type == "active loans")
                return ActiveLoansReport(fromDate, toDate);

            if (type == "overdue loans")
                return OverdueLoansReport();

            if (type == "fines report")
                return FinesReport();

            if (type == "reservations report")
                return ReservationsReport(fromDate, toDate);

            if (type == "member activity")
                return MemberActivityReport();

            return new DataTable();
        }

        private DataTable InventoryReport()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Book");
            table.Columns.Add("ISBN");
            table.Columns.Add("Total Copies");
            table.Columns.Add("Available");
            table.Columns.Add("Borrowed");
            table.Columns.Add("Lost");
            table.Columns.Add("Damaged");

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    b.Title,
    b.ISBN,
    COUNT(bc.CopyId) AS TotalCopies,
    SUM(CASE WHEN bc.Status = N'Available' THEN 1 ELSE 0 END) AS AvailableCopies,
    SUM(CASE WHEN bc.Status = N'Borrowed' THEN 1 ELSE 0 END) AS BorrowedCopies,
    SUM(CASE WHEN bc.Status = N'Lost' THEN 1 ELSE 0 END) AS LostCopies,
    SUM(CASE WHEN bc.Status = N'Damaged' THEN 1 ELSE 0 END) AS DamagedCopies
FROM Books b
LEFT JOIN BookCopies bc ON b.BookId = bc.BookId
GROUP BY b.Title, b.ISBN
ORDER BY b.Title;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        table.Rows.Add(
                            reader["Title"].ToString(),
                            reader["ISBN"].ToString(),
                            reader["TotalCopies"].ToString(),
                            reader["AvailableCopies"].ToString(),
                            reader["BorrowedCopies"].ToString(),
                            reader["LostCopies"].ToString(),
                            reader["DamagedCopies"].ToString()
                        );
                    }
                }
            }

            return table;
        }

        private DataTable ActiveLoansReport(DateTime fromDate, DateTime toDate)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Loan ID");
            table.Columns.Add("Member");
            table.Columns.Add("Book");
            table.Columns.Add("Barcode");
            table.Columns.Add("Issue Date");
            table.Columns.Add("Due Date");
            table.Columns.Add("Status");

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    l.LoanId,
    m.FullName AS MemberName,
    b.Title AS BookTitle,
    bc.Barcode,
    l.IssueDate,
    l.DueDate,
    l.Status
FROM Loans l
INNER JOIN Members m ON l.MemberId = m.MemberId
INNER JOIN BookCopies bc ON l.CopyId = bc.CopyId
INNER JOIN Books b ON bc.BookId = b.BookId
WHERE l.Status = N'Active'
AND l.IssueDate >= @FromDate
AND l.IssueDate <= @ToDate
ORDER BY l.IssueDate DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    command.Parameters.AddWithValue("@ToDate", toDate.Date);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            table.Rows.Add(
                                reader["LoanId"].ToString(),
                                reader["MemberName"].ToString(),
                                reader["BookTitle"].ToString(),
                                reader["Barcode"].ToString(),
                                Convert.ToDateTime(reader["IssueDate"]).ToShortDateString(),
                                Convert.ToDateTime(reader["DueDate"]).ToShortDateString(),
                                reader["Status"].ToString()
                            );
                        }
                    }
                }
            }

            return table;
        }

        private DataTable OverdueLoansReport()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Loan ID");
            table.Columns.Add("Member");
            table.Columns.Add("Book");
            table.Columns.Add("Barcode");
            table.Columns.Add("Due Date");
            table.Columns.Add("Overdue Days");

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    l.LoanId,
    m.FullName AS MemberName,
    b.Title AS BookTitle,
    bc.Barcode,
    l.DueDate,
    DATEDIFF(DAY, l.DueDate, CAST(GETDATE() AS DATE)) AS OverdueDays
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
                        table.Rows.Add(
                            reader["LoanId"].ToString(),
                            reader["MemberName"].ToString(),
                            reader["BookTitle"].ToString(),
                            reader["Barcode"].ToString(),
                            Convert.ToDateTime(reader["DueDate"]).ToShortDateString(),
                            reader["OverdueDays"].ToString()
                        );
                    }
                }
            }

            return table;
        }

        private DataTable FinesReport()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Fine ID");
            table.Columns.Add("Loan ID");
            table.Columns.Add("Member");
            table.Columns.Add("Book");
            table.Columns.Add("Amount");
            table.Columns.Add("Status");
            table.Columns.Add("Paid At");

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
    f.Status,
    f.PaidAt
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
                        string paidAt = reader["PaidAt"] == DBNull.Value
                            ? "-"
                            : Convert.ToDateTime(reader["PaidAt"]).ToString("yyyy-MM-dd HH:mm");

                        table.Rows.Add(
                            reader["FineId"].ToString(),
                            reader["LoanId"].ToString(),
                            reader["MemberName"].ToString(),
                            reader["BookTitle"].ToString(),
                            Convert.ToDecimal(reader["Amount"]).ToString("0.00"),
                            reader["Status"].ToString(),
                            paidAt
                        );
                    }
                }
            }

            return table;
        }

        private DataTable ReservationsReport(DateTime fromDate, DateTime toDate)
        {
            DataTable table = new DataTable();

            table.Columns.Add("Reservation ID");
            table.Columns.Add("Member");
            table.Columns.Add("Book");
            table.Columns.Add("Reserved At");
            table.Columns.Add("Expires At");
            table.Columns.Add("Status");

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    r.ReservationId,
    m.FullName AS MemberName,
    b.Title AS BookTitle,
    r.ReservedAt,
    r.ExpiresAt,
    r.Status
FROM Reservations r
INNER JOIN Members m ON r.MemberId = m.MemberId
INNER JOIN Books b ON r.BookId = b.BookId
WHERE CAST(r.ReservedAt AS DATE) >= @FromDate
AND CAST(r.ReservedAt AS DATE) <= @ToDate
ORDER BY r.ReservedAt DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FromDate", fromDate.Date);
                    command.Parameters.AddWithValue("@ToDate", toDate.Date);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            table.Rows.Add(
                                reader["ReservationId"].ToString(),
                                reader["MemberName"].ToString(),
                                reader["BookTitle"].ToString(),
                                Convert.ToDateTime(reader["ReservedAt"]).ToShortDateString(),
                                Convert.ToDateTime(reader["ExpiresAt"]).ToShortDateString(),
                                reader["Status"].ToString()
                            );
                        }
                    }
                }
            }

            return table;
        }

        private DataTable MemberActivityReport()
        {
            DataTable table = new DataTable();

            table.Columns.Add("Member ID");
            table.Columns.Add("Member");
            table.Columns.Add("Active Loans");
            table.Columns.Add("Reservations");
            table.Columns.Add("Fines");

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    m.MemberId,
    m.FullName,
    (
        SELECT COUNT(*)
        FROM Loans l
        WHERE l.MemberId = m.MemberId
        AND l.Status = N'Active'
    ) AS ActiveLoans,
    (
        SELECT COUNT(*)
        FROM Reservations r
        WHERE r.MemberId = m.MemberId
    ) AS ReservationsCount,
    (
        SELECT COUNT(*)
        FROM Fines f
        INNER JOIN Loans l2 ON f.LoanId = l2.LoanId
        WHERE l2.MemberId = m.MemberId
    ) AS FinesCount
FROM Members m
ORDER BY m.FullName;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        table.Rows.Add(
                            reader["MemberId"].ToString(),
                            reader["FullName"].ToString(),
                            reader["ActiveLoans"].ToString(),
                            reader["ReservationsCount"].ToString(),
                            reader["FinesCount"].ToString()
                        );
                    }
                }
            }

            return table;
        }
    }
}