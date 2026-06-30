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
    public class ReservationService
    {
        public List<ReservationListItem> GetReservationItems()
        {
            List<ReservationListItem> reservations = new List<ReservationListItem>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT
    r.ReservationId,
    r.MemberId,
    m.FullName AS MemberName,
    r.BookId,
    b.Title AS BookTitle,
    r.ReservedAt,
    r.ExpiresAt,
    r.Status
FROM Reservations r
INNER JOIN Members m ON r.MemberId = m.MemberId
INNER JOIN Books b ON r.BookId = b.BookId
ORDER BY r.ReservedAt DESC;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        reservations.Add(new ReservationListItem
                        {
                            ReservationId = Convert.ToInt32(reader["ReservationId"]),
                            MemberId = Convert.ToInt32(reader["MemberId"]),
                            MemberName = reader["MemberName"].ToString(),
                            BookId = Convert.ToInt32(reader["BookId"]),
                            BookTitle = reader["BookTitle"].ToString(),
                            ReservedAt = Convert.ToDateTime(reader["ReservedAt"]),
                            ExpiresAt = Convert.ToDateTime(reader["ExpiresAt"]),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }

            return reservations;
        }

        public ValidationResult CreateReservation(int memberId, int bookId)
        {
            ValidationResult result = new ValidationResult();

            Guard.Positive(result, memberId, "Member");
            Guard.Positive(result, bookId, "Book");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string duplicateSql = @"
SELECT COUNT(*)
FROM Reservations
WHERE MemberId = @MemberId
AND BookId = @BookId
AND Status = N'Pending';";

                using (SqlCommand duplicateCommand = new SqlCommand(duplicateSql, connection))
                {
                    duplicateCommand.Parameters.AddWithValue("@MemberId", memberId);
                    duplicateCommand.Parameters.AddWithValue("@BookId", bookId);

                    int duplicate = Convert.ToInt32(duplicateCommand.ExecuteScalar());

                    if (duplicate > 0)
                    {
                        result.AddError("This member already has a pending reservation for this book.");
                        return result;
                    }
                }

                string insertSql = @"
INSERT INTO Reservations
(MemberId, BookId, ReservedAt, ExpiresAt, Status)
VALUES
(@MemberId, @BookId, SYSDATETIME(), DATEADD(DAY, 7, SYSDATETIME()), N'Pending');";

                using (SqlCommand command = new SqlCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", memberId);
                    command.Parameters.AddWithValue("@BookId", bookId);
                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult ConfirmReservation(int reservationId)
        {
            return UpdateReservationStatus(reservationId, "Confirmed");
        }

        public ValidationResult CancelReservation(int reservationId)
        {
            return UpdateReservationStatus(reservationId, "Cancelled");
        }

        public ValidationResult ExpireReservation(int reservationId)
        {
            return UpdateReservationStatus(reservationId, "Expired");
        }

        private ValidationResult UpdateReservationStatus(int reservationId, string status)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
UPDATE Reservations
SET Status = @Status
WHERE ReservationId = @ReservationId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@ReservationId", reservationId);
                    command.Parameters.AddWithValue("@Status", status);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Reservation not found.");
                }
            }

            return result;
        }
    }
}