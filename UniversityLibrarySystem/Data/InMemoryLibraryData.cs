using System;
using System.Collections.Generic;
using System.Linq;
using UniversityLibrarySystem.Models;
using UniversityLibrarySystem.Models.Enums;
using UniversityLibrarySystem.Security;

namespace UniversityLibrarySystem.Data
{
    public class InMemoryLibraryData
    {
        public List<User> Users { get; private set; }

        public List<Member> Members { get; private set; }

        public List<Librarian> Librarians { get; private set; }

        public List<Category> Categories { get; private set; }

        public List<Author> Authors { get; private set; }

        public List<Book> Books { get; private set; }

        public List<BookAuthor> BookAuthors { get; private set; }

        public List<BookCopy> BookCopies { get; private set; }

        public List<Loan> Loans { get; private set; }

        public List<Fine> Fines { get; private set; }

        public List<Reservation> Reservations { get; private set; }

        public List<Notification> Notifications { get; private set; }

        public List<AuditLog> AuditLogs { get; private set; }

        public List<BackupRecord> BackupRecords { get; private set; }

        public AppSettings Settings { get; private set; }

        public InMemoryLibraryData()
        {
            Users = new List<User>();
            Members = new List<Member>();
            Librarians = new List<Librarian>();
            Categories = new List<Category>();
            Authors = new List<Author>();
            Books = new List<Book>();
            BookAuthors = new List<BookAuthor>();
            BookCopies = new List<BookCopy>();
            Loans = new List<Loan>();
            Fines = new List<Fine>();
            Reservations = new List<Reservation>();
            Notifications = new List<Notification>();
            AuditLogs = new List<AuditLog>();
            BackupRecords = new List<BackupRecord>();

            Settings = new AppSettings();

            Seed();
        }

        private void Seed()
        {
            SeedUsers();
            SeedCatalog();
            SeedMembersAndLibrarians();
            SeedLoans();
        }

        private void SeedUsers()
        {
            Users.Add(new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = PasswordHasher.HashPassword("Admin@123"),
                Role = UserRole.Administrator,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            Users.Add(new User
            {
                UserId = 2,
                Username = "librarian",
                PasswordHash = PasswordHasher.HashPassword("Lib@123"),
                Role = UserRole.Librarian,
                IsActive = true,
                CreatedAt = DateTime.Now
            });

            Users.Add(new User
            {
                UserId = 3,
                Username = "member",
                PasswordHash = PasswordHasher.HashPassword("Member@123"),
                Role = UserRole.Member,
                IsActive = true,
                CreatedAt = DateTime.Now
            });
        }

        private void SeedCatalog()
        {
            Categories.Add(new Category
            {
                CategoryId = 1,
                Name = "Computer Science",
                Description = "Programming, software engineering and databases"
            });

            Categories.Add(new Category
            {
                CategoryId = 2,
                Name = "Engineering",
                Description = "Engineering references"
            });

            Categories.Add(new Category
            {
                CategoryId = 3,
                Name = "Business",
                Description = "Management, accounting and business books"
            });

            Authors.Add(new Author
            {
                AuthorId = 1,
                FullName = "Robert C. Martin",
                Biography = "Software engineering author"
            });

            Authors.Add(new Author
            {
                AuthorId = 2,
                FullName = "Erich Gamma",
                Biography = "Design patterns author"
            });

            Authors.Add(new Author
            {
                AuthorId = 3,
                FullName = "Abraham Silberschatz",
                Biography = "Database systems author"
            });

            Books.Add(new Book
            {
                BookId = 1,
                CategoryId = 1,
                ISBN = "9780132350884",
                Title = "Clean Code",
                Publisher = "Prentice Hall",
                PublishYear = 2008
            });

            Books.Add(new Book
            {
                BookId = 2,
                CategoryId = 1,
                ISBN = "9780201633610",
                Title = "Design Patterns",
                Publisher = "Addison-Wesley",
                PublishYear = 1994
            });

            Books.Add(new Book
            {
                BookId = 3,
                CategoryId = 1,
                ISBN = "9780073523323",
                Title = "Database System Concepts",
                Publisher = "McGraw-Hill",
                PublishYear = 2010
            });

            BookAuthors.Add(new BookAuthor
            {
                BookId = 1,
                AuthorId = 1
            });

            BookAuthors.Add(new BookAuthor
            {
                BookId = 2,
                AuthorId = 2
            });

            BookAuthors.Add(new BookAuthor
            {
                BookId = 3,
                AuthorId = 3
            });

            BookCopies.Add(new BookCopy
            {
                CopyId = 1,
                BookId = 1,
                Barcode = "B001",
                ShelfLocation = "A-01",
                Status = BookCopyStatus.Available
            });

            BookCopies.Add(new BookCopy
            {
                CopyId = 2,
                BookId = 1,
                Barcode = "B002",
                ShelfLocation = "A-02",
                Status = BookCopyStatus.Borrowed
            });

            BookCopies.Add(new BookCopy
            {
                CopyId = 3,
                BookId = 2,
                Barcode = "B003",
                ShelfLocation = "B-01",
                Status = BookCopyStatus.Available
            });

            BookCopies.Add(new BookCopy
            {
                CopyId = 4,
                BookId = 3,
                Barcode = "B004",
                ShelfLocation = "C-01",
                Status = BookCopyStatus.Available
            });
        }

        private void SeedMembersAndLibrarians()
        {
            Members.Add(new Member
            {
                MemberId = 1,
                UserId = 3,
                FullName = "Omar Ahmad",
                Email = "omar@example.com",
                Phone = "0999999999",
                Status = MemberStatus.Active,
                BorrowingLimit = 3,
                CreatedAt = DateTime.Now
            });

            Members.Add(new Member
            {
                MemberId = 2,
                UserId = null,
                FullName = "Sara Khaled",
                Email = "sara@example.com",
                Phone = "0988888888",
                Status = MemberStatus.Active,
                BorrowingLimit = 3,
                CreatedAt = DateTime.Now
            });

            Librarians.Add(new Librarian
            {
                LibrarianId = 1,
                UserId = 2,
                EmployeeNo = "LIB-001",
                FullName = "Main Librarian"
            });
        }

        private void SeedLoans()
        {
            Loans.Add(new Loan
            {
                LoanId = 1,
                MemberId = 1,
                CopyId = 2,
                LibrarianId = 1,
                IssueDate = DateTime.Today.AddDays(-5),
                DueDate = DateTime.Today.AddDays(9),
                ReturnDate = null,
                Status = LoanStatus.Active
            });
        }

        public int GetNextUserId()
        {
            if (!Users.Any())
                return 1;

            return Users.Max(u => u.UserId) + 1;
        }

        public int GetNextMemberId()                
        {
            if (!Members.Any())
                return 1;

            return Members.Max(m => m.MemberId) + 1;
        }

        public int GetNextLibrarianId()
        {
            if (!Librarians.Any())
                return 1;

            return Librarians.Max(l => l.LibrarianId) + 1;
        }

        public int GetNextCategoryId()
        {
            if (!Categories.Any())
                return 1;

            return Categories.Max(c => c.CategoryId) + 1;
        }

        public int GetNextAuthorId()
        {
            if (!Authors.Any())
                return 1;

            return Authors.Max(a => a.AuthorId) + 1;
        }

        public int GetNextBookId()
        {
            if (!Books.Any())
                return 1;

            return Books.Max(b => b.BookId) + 1;
        }

        public int GetNextBookCopyId()
        {
            if (!BookCopies.Any())
                return 1;

            return BookCopies.Max(c => c.CopyId) + 1;
        }

        public int GetNextLoanId()
        {
            if (!Loans.Any())
                return 1;

            return Loans.Max(l => l.LoanId) + 1;
        }

        public int GetNextFineId()
        {
            if (!Fines.Any())
                return 1;

            return Fines.Max(f => f.FineId) + 1;
        }

        public int GetNextReservationId()
        {
            if (!Reservations.Any())
                return 1;

            return Reservations.Max(r => r.ReservationId) + 1;
        }

        public int GetNextNotificationId()
        {
            if (!Notifications.Any())
                return 1;

            return Notifications.Max(n => n.NotificationId) + 1;
        }

        public int GetNextAuditLogId()
        {
            if (!AuditLogs.Any())
                return 1;

            return AuditLogs.Max(a => a.LogId) + 1;
        }

        public int GetNextBackupId()
        {
            if (!BackupRecords.Any())
                return 1;

            return BackupRecords.Max(b => b.BackupId) + 1;
        }
    }
}
