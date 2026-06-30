using System;
using UniversityLibrarySystem.Security;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;

namespace UniversityLibrarySystem.Data
{
    public static class SqlDatabaseInitializer
    {
        public static void EnsureCreated()
        {
            EnsureDatabase();
            EnsureTables();
            SeedDefaultData();
        }

        private static void EnsureDatabase()
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateMasterConnection())
            {
                connection.Open();

                string sql = @"
IF DB_ID(N'UniversityLibrarySystemDb') IS NULL
BEGIN
    CREATE DATABASE UniversityLibrarySystemDb;
END";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void EnsureTables()
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
IF OBJECT_ID('Users', 'U') IS NULL
BEGIN
    CREATE TABLE Users
    (
        UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(MAX) NOT NULL,
        Role NVARCHAR(50) NOT NULL,
        IsActive BIT NOT NULL,
        CreatedAt DATETIME2 NOT NULL
    );
END

IF OBJECT_ID('AppSettings', 'U') IS NULL
BEGIN
    CREATE TABLE AppSettings
    (
        SettingsId INT IDENTITY(1,1) PRIMARY KEY,
        DefaultBorrowDays INT NOT NULL,
        FinePerDay DECIMAL(18,2) NOT NULL,
        MaxBorrowedBooks INT NOT NULL,
        ReservationExpiryDays INT NOT NULL
    );
END

IF OBJECT_ID('BackupRecords', 'U') IS NULL
BEGIN
    CREATE TABLE BackupRecords
    (
        BackupId INT IDENTITY(1,1) PRIMARY KEY,
        BackupPath NVARCHAR(500) NOT NULL,
        FileName NVARCHAR(250) NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        CreatedBy NVARCHAR(100) NOT NULL,
        Status NVARCHAR(100) NOT NULL
    );
END

IF OBJECT_ID('Categories', 'U') IS NULL
BEGIN
    CREATE TABLE Categories
    (
        CategoryId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(150) NOT NULL UNIQUE,
        Description NVARCHAR(500) NULL
    );
END

IF OBJECT_ID('Authors', 'U') IS NULL
BEGIN
    CREATE TABLE Authors
    (
        AuthorId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(200) NOT NULL UNIQUE,
        Biography NVARCHAR(1000) NULL
    );
END

IF OBJECT_ID('Books', 'U') IS NULL
BEGIN
    CREATE TABLE Books
    (
        BookId INT IDENTITY(1,1) PRIMARY KEY,
        CategoryId INT NOT NULL,
        ISBN NVARCHAR(50) NOT NULL UNIQUE,
        Title NVARCHAR(250) NOT NULL,
        Publisher NVARCHAR(200) NOT NULL,
        PublishYear INT NOT NULL,
        CONSTRAINT FK_Books_Categories FOREIGN KEY(CategoryId) REFERENCES Categories(CategoryId)
    );
END

IF OBJECT_ID('BookAuthors', 'U') IS NULL
BEGIN
    CREATE TABLE BookAuthors
    (
        BookId INT NOT NULL,
        AuthorId INT NOT NULL,
        CONSTRAINT PK_BookAuthors PRIMARY KEY(BookId, AuthorId),
        CONSTRAINT FK_BookAuthors_Books FOREIGN KEY(BookId) REFERENCES Books(BookId),
        CONSTRAINT FK_BookAuthors_Authors FOREIGN KEY(AuthorId) REFERENCES Authors(AuthorId)
    );
END

IF OBJECT_ID('BookCopies', 'U') IS NULL
BEGIN
    CREATE TABLE BookCopies
    (
        CopyId INT IDENTITY(1,1) PRIMARY KEY,
        BookId INT NOT NULL,
        Barcode NVARCHAR(100) NOT NULL UNIQUE,
        ShelfLocation NVARCHAR(100) NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        CONSTRAINT FK_BookCopies_Books FOREIGN KEY(BookId) REFERENCES Books(BookId)
    );
END

IF OBJECT_ID('Members', 'U') IS NULL
BEGIN
    CREATE TABLE Members
    (
        MemberId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NULL,
        FullName NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL UNIQUE,
        Phone NVARCHAR(50) NULL,
        Status NVARCHAR(50) NOT NULL,
        BorrowingLimit INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        CONSTRAINT FK_Members_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
    );
END

IF OBJECT_ID('Librarians', 'U') IS NULL
BEGIN
    CREATE TABLE Librarians
    (
        LibrarianId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        EmployeeNo NVARCHAR(100) NOT NULL UNIQUE,
        FullName NVARCHAR(200) NOT NULL,
        CONSTRAINT FK_Librarians_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
    );
END

IF OBJECT_ID('Loans', 'U') IS NULL
BEGIN
    CREATE TABLE Loans
    (
        LoanId INT IDENTITY(1,1) PRIMARY KEY,
        MemberId INT NOT NULL,
        CopyId INT NOT NULL,
        LibrarianId INT NOT NULL,
        IssueDate DATE NOT NULL,
        DueDate DATE NOT NULL,
        ReturnDate DATE NULL,
        Status NVARCHAR(50) NOT NULL,
        CONSTRAINT FK_Loans_Members FOREIGN KEY(MemberId) REFERENCES Members(MemberId),
        CONSTRAINT FK_Loans_BookCopies FOREIGN KEY(CopyId) REFERENCES BookCopies(CopyId),
        CONSTRAINT FK_Loans_Librarians FOREIGN KEY(LibrarianId) REFERENCES Librarians(LibrarianId)
    );
END

IF OBJECT_ID('Fines', 'U') IS NULL
BEGIN
    CREATE TABLE Fines
    (
        FineId INT IDENTITY(1,1) PRIMARY KEY,
        LoanId INT NOT NULL,
        Amount DECIMAL(18,2) NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        PaidAt DATETIME2 NULL,
        CONSTRAINT FK_Fines_Loans FOREIGN KEY(LoanId) REFERENCES Loans(LoanId)
    );
END

IF OBJECT_ID('Reservations', 'U') IS NULL
BEGIN
    CREATE TABLE Reservations
    (
        ReservationId INT IDENTITY(1,1) PRIMARY KEY,
        MemberId INT NOT NULL,
        BookId INT NOT NULL,
        ReservedAt DATETIME2 NOT NULL,
        ExpiresAt DATETIME2 NOT NULL,
        Status NVARCHAR(50) NOT NULL,
        CONSTRAINT FK_Reservations_Members FOREIGN KEY(MemberId) REFERENCES Members(MemberId),
        CONSTRAINT FK_Reservations_Books FOREIGN KEY(BookId) REFERENCES Books(BookId)
    );
END

IF OBJECT_ID('Notifications', 'U') IS NULL
BEGIN
    CREATE TABLE Notifications
    (
        NotificationId INT IDENTITY(1,1) PRIMARY KEY,
        MemberId INT NOT NULL,
        Message NVARCHAR(1000) NOT NULL,
        Type NVARCHAR(100) NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        SentAt DATETIME2 NULL,
        CONSTRAINT FK_Notifications_Members FOREIGN KEY(MemberId) REFERENCES Members(MemberId)
    );
END

IF OBJECT_ID('AuditLogs', 'U') IS NULL
BEGIN
    CREATE TABLE AuditLogs
    (
        LogId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        Action NVARCHAR(200) NOT NULL,
        EntityName NVARCHAR(100) NOT NULL,
        EntityId INT NOT NULL,
        CreatedAt DATETIME2 NOT NULL,
        CONSTRAINT FK_AuditLogs_Users FOREIGN KEY(UserId) REFERENCES Users(UserId)
    );
IF OBJECT_ID('ErrorLogs', 'U') IS NULL
BEGIN
    CREATE TABLE ErrorLogs
    (
        ErrorLogId INT IDENTITY(1,1) PRIMARY KEY,
        Source NVARCHAR(200) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        StackTrace NVARCHAR(MAX) NULL,
        UserName NVARCHAR(100) NULL,
        CreatedAt DATETIME2 NOT NULL
    );
END
";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void SeedDefaultData()
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                SeedUsers(connection);
                SeedSettings(connection);
                SeedCatalog(connection);
                SeedMembersAndLibrarians(connection);
                SeedLoans(connection);
            }
        }

        private static void SeedUsers(SqlConnection connection)
        {
            string countSql = "SELECT COUNT(*) FROM Users;";

            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                int count = Convert.ToInt32(countCommand.ExecuteScalar());

                if (count > 0)
                    return;
            }

            InsertUser(connection, "admin", "Admin@123", UserRole.Administrator);
            InsertUser(connection, "librarian", "Lib@123", UserRole.Librarian);
            InsertUser(connection, "member", "Member@123", UserRole.Member);
        }

        private static void InsertUser(SqlConnection connection, string username, string password, UserRole role)
        {
            string sql = @"
INSERT INTO Users
(Username, PasswordHash, Role, IsActive, CreatedAt)
VALUES
(@Username, @PasswordHash, @Role, @IsActive, @CreatedAt);";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@PasswordHash", PasswordHasher.HashPassword(password));
                command.Parameters.AddWithValue("@Role", role.ToString());
                command.Parameters.AddWithValue("@IsActive", true);
                command.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

                command.ExecuteNonQuery();
            }
        }

        private static void SeedSettings(SqlConnection connection)
        {
            string countSql = "SELECT COUNT(*) FROM AppSettings;";

            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                int count = Convert.ToInt32(countCommand.ExecuteScalar());

                if (count > 0)
                    return;
            }

            string sql = @"
INSERT INTO AppSettings
(DefaultBorrowDays, FinePerDay, MaxBorrowedBooks, ReservationExpiryDays)
VALUES
(14, 1.00, 3, 7);";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void SeedCatalog(SqlConnection connection)
        {
            string countSql = "SELECT COUNT(*) FROM Categories;";

            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                int count = Convert.ToInt32(countCommand.ExecuteScalar());

                if (count > 0)
                    return;
            }

            string sql = @"
INSERT INTO Categories (Name, Description)
VALUES
(N'Computer Science', N'Programming, software engineering and databases'),
(N'Engineering', N'Engineering references'),
(N'Business', N'Management, accounting and business books');

INSERT INTO Authors (FullName, Biography)
VALUES
(N'Robert C. Martin', N'Software engineering author'),
(N'Erich Gamma', N'Design patterns author'),
(N'Abraham Silberschatz', N'Database systems author');

INSERT INTO Books (CategoryId, ISBN, Title, Publisher, PublishYear)
VALUES
(1, N'9780132350884', N'Clean Code', N'Prentice Hall', 2008),
(1, N'9780201633610', N'Design Patterns', N'Addison-Wesley', 1994),
(1, N'9780073523323', N'Database System Concepts', N'McGraw-Hill', 2010);

INSERT INTO BookAuthors (BookId, AuthorId)
VALUES
(1, 1),
(2, 2),
(3, 3);

INSERT INTO BookCopies (BookId, Barcode, ShelfLocation, Status)
VALUES
(1, N'B001', N'A-01', N'Available'),
(1, N'B002', N'A-02', N'Borrowed'),
(2, N'B003', N'B-01', N'Available'),
(3, N'B004', N'C-01', N'Available');
";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void SeedMembersAndLibrarians(SqlConnection connection)
        {
            string countSql = "SELECT COUNT(*) FROM Members;";

            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                int count = Convert.ToInt32(countCommand.ExecuteScalar());

                if (count > 0)
                    return;
            }

            string sql = @"
INSERT INTO Members
(UserId, FullName, Email, Phone, Status, BorrowingLimit, CreatedAt)
VALUES
(3, N'Omar Ahmad', N'omar@example.com', N'0999999999', N'Active', 3, SYSDATETIME()),
(NULL, N'Sara Khaled', N'sara@example.com', N'0988888888', N'Active', 3, SYSDATETIME());

INSERT INTO Librarians
(UserId, EmployeeNo, FullName)
VALUES
(2, N'LIB-001', N'Main Librarian');
";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }

        private static void SeedLoans(SqlConnection connection)
        {
            string countSql = "SELECT COUNT(*) FROM Loans;";

            using (SqlCommand countCommand = new SqlCommand(countSql, connection))
            {
                int count = Convert.ToInt32(countCommand.ExecuteScalar());

                if (count > 0)
                    return;
            }

            string sql = @"
INSERT INTO Loans
(MemberId, CopyId, LibrarianId, IssueDate, DueDate, ReturnDate, Status)
VALUES
(1, 2, 1, DATEADD(DAY, -5, CAST(GETDATE() AS DATE)), DATEADD(DAY, 9, CAST(GETDATE() AS DATE)), NULL, N'Active');
";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
