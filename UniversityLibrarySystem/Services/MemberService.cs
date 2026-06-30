using System;
using System.Collections.Generic;
using UniversityLibrarySystem.Data;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Models.Enums;
using UniversityLibrarySystem.Validation;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;
using SqlDataReader = Microsoft.Data.SqlClient.SqlDataReader;

namespace UniversityLibrarySystem.Services
{
    public class MemberService
    {
        public List<Member> GetMembers()
        {
            List<Member> members = new List<Member>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT MemberId, UserId, FullName, Email, Phone, Status, BorrowingLimit, CreatedAt
FROM Members
ORDER BY FullName;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        MemberStatus status;

                        if (!Enum.TryParse(reader["Status"].ToString(), out status))
                            status = MemberStatus.Active;

                        members.Add(new Member
                        {
                            MemberId = Convert.ToInt32(reader["MemberId"]),
                            UserId = reader["UserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                            Status = status,
                            BorrowingLimit = Convert.ToInt32(reader["BorrowingLimit"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        });
                    }
                }
            }

            return members;
        }

        public Member FindById(int memberId)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT MemberId, UserId, FullName, Email, Phone, Status, BorrowingLimit, CreatedAt
FROM Members
WHERE MemberId = @MemberId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", memberId);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                            return null;

                        MemberStatus status;

                        if (!Enum.TryParse(reader["Status"].ToString(), out status))
                            status = MemberStatus.Active;

                        return new Member
                        {
                            MemberId = Convert.ToInt32(reader["MemberId"]),
                            UserId = reader["UserId"] == DBNull.Value ? (int?)null : Convert.ToInt32(reader["UserId"]),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Phone = reader["Phone"] == DBNull.Value ? string.Empty : reader["Phone"].ToString(),
                            Status = status,
                            BorrowingLimit = Convert.ToInt32(reader["BorrowingLimit"]),
                            CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
                        };
                    }
                }
            }
        }

        public ValidationResult AddMember(Member member)
        {
            ValidationResult result = ValidateMember(member, 0);

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (EmailExists(connection, member.Email, 0))
                {
                    result.AddError("Email already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO Members
(UserId, FullName, Email, Phone, Status, BorrowingLimit, CreatedAt)
VALUES
(@UserId, @FullName, @Email, @Phone, @Status, @BorrowingLimit, @CreatedAt);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@UserId", DBNull.Value);
                    command.Parameters.AddWithValue("@FullName", member.FullName.Trim());
                    command.Parameters.AddWithValue("@Email", member.Email.Trim());
                    command.Parameters.AddWithValue("@Phone", member.Phone ?? string.Empty);
                    command.Parameters.AddWithValue("@Status", member.Status.ToString());
                    command.Parameters.AddWithValue("@BorrowingLimit", member.BorrowingLimit);
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateMember(Member member)
        {
            ValidationResult result = ValidateMember(member, member.MemberId);

            if (member.MemberId <= 0)
                result.AddError("Invalid member.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (EmailExists(connection, member.Email, member.MemberId))
                {
                    result.AddError("Email already exists.");
                    return result;
                }

                string sql = @"
UPDATE Members
SET FullName = @FullName,
    Email = @Email,
    Phone = @Phone,
    Status = @Status,
    BorrowingLimit = @BorrowingLimit
WHERE MemberId = @MemberId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", member.MemberId);
                    command.Parameters.AddWithValue("@FullName", member.FullName.Trim());
                    command.Parameters.AddWithValue("@Email", member.Email.Trim());
                    command.Parameters.AddWithValue("@Phone", member.Phone ?? string.Empty);
                    command.Parameters.AddWithValue("@Status", member.Status.ToString());
                    command.Parameters.AddWithValue("@BorrowingLimit", member.BorrowingLimit);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Member not found.");
                }
            }

            return result;
        }

        public ValidationResult DeleteMember(int memberId)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string activeLoanSql = @"
SELECT COUNT(*)
FROM Loans
WHERE MemberId = @MemberId AND Status = N'Active';";

                using (SqlCommand activeLoanCommand = new SqlCommand(activeLoanSql, connection))
                {
                    activeLoanCommand.Parameters.AddWithValue("@MemberId", memberId);

                    int activeLoans = Convert.ToInt32(activeLoanCommand.ExecuteScalar());

                    if (activeLoans > 0)
                    {
                        result.AddError("Cannot delete member because member has active loans.");
                        return result;
                    }
                }

                string reservationSql = @"
SELECT COUNT(*)
FROM Reservations
WHERE MemberId = @MemberId AND Status = N'Pending';";

                using (SqlCommand reservationCommand = new SqlCommand(reservationSql, connection))
                {
                    reservationCommand.Parameters.AddWithValue("@MemberId", memberId);

                    int reservations = Convert.ToInt32(reservationCommand.ExecuteScalar());

                    if (reservations > 0)
                    {
                        result.AddError("Cannot delete member because member has pending reservations.");
                        return result;
                    }
                }

                string sql = "DELETE FROM Members WHERE MemberId = @MemberId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", memberId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Member not found.");
                }
            }

            return result;
        }

        public int GetActiveLoansCount(int memberId)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT COUNT(*)
FROM Loans
WHERE MemberId = @MemberId AND Status = N'Active';";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@MemberId", memberId);

                    return Convert.ToInt32(command.ExecuteScalar());
                }
            }
        }

        private ValidationResult ValidateMember(Member member, int currentMemberId)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, member.FullName, "Full name");
            Guard.Required(result, member.Email, "Email");
            Guard.Positive(result, member.BorrowingLimit, "Borrowing limit");

            return result;
        }

        private bool EmailExists(SqlConnection connection, string email, int currentMemberId)
        {
            string sql = @"
SELECT COUNT(*)
FROM Members
WHERE LOWER(Email) = LOWER(@Email)
AND MemberId <> @CurrentMemberId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Email", email.Trim());
                command.Parameters.AddWithValue("@CurrentMemberId", currentMemberId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }
    }
}