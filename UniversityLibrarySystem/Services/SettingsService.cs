using System;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Validation;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class SettingsService
    {
        public AppSettings GetSettings()
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT TOP 1 DefaultBorrowDays, FinePerDay, MaxBorrowedBooks, ReservationExpiryDays
FROM AppSettings
ORDER BY SettingsId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new AppSettings
                        {
                            DefaultBorrowDays = Convert.ToInt32(reader["DefaultBorrowDays"]),
                            FinePerDay = Convert.ToDecimal(reader["FinePerDay"]),
                            MaxBorrowedBooks = Convert.ToInt32(reader["MaxBorrowedBooks"]),
                            ReservationExpiryDays = Convert.ToInt32(reader["ReservationExpiryDays"])
                        };
                    }
                }
            }

            return new AppSettings();
        }

        public ValidationResult SaveSettings(AppSettings settings)
        {
            ValidationResult result = new ValidationResult();

            if (settings == null)
            {
                result.AddError("Settings object is required.");
                return result;
            }

            Guard.Positive(result, settings.DefaultBorrowDays, "Default borrow days");
            Guard.NonNegative(result, settings.FinePerDay, "Fine per day");
            Guard.Positive(result, settings.MaxBorrowedBooks, "Max borrowed books");
            Guard.Positive(result, settings.ReservationExpiryDays, "Reservation expiry days");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
IF EXISTS (SELECT 1 FROM AppSettings)
BEGIN
    UPDATE AppSettings
    SET DefaultBorrowDays = @DefaultBorrowDays,
        FinePerDay = @FinePerDay,
        MaxBorrowedBooks = @MaxBorrowedBooks,
        ReservationExpiryDays = @ReservationExpiryDays;
END
ELSE
BEGIN
    INSERT INTO AppSettings
    (DefaultBorrowDays, FinePerDay, MaxBorrowedBooks, ReservationExpiryDays)
    VALUES
    (@DefaultBorrowDays, @FinePerDay, @MaxBorrowedBooks, @ReservationExpiryDays);
END";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@DefaultBorrowDays", settings.DefaultBorrowDays);
                    command.Parameters.AddWithValue("@FinePerDay", settings.FinePerDay);
                    command.Parameters.AddWithValue("@MaxBorrowedBooks", settings.MaxBorrowedBooks);
                    command.Parameters.AddWithValue("@ReservationExpiryDays", settings.ReservationExpiryDays);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }
    }
}