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
    public class CatalogService
    {
        public List<Category> GetCategories()
        {
            List<Category> categories = new List<Category>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT CategoryId, Name, Description
FROM Categories
ORDER BY Name;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        categories.Add(new Category
                        {
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            Name = reader["Name"].ToString(),
                            Description = reader["Description"] == DBNull.Value
                                ? string.Empty
                                : reader["Description"].ToString()
                        });
                    }
                }
            }

            return categories;
        }

        public List<Author> GetAuthors()
        {
            List<Author> authors = new List<Author>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT AuthorId, FullName, Biography
FROM Authors
ORDER BY FullName;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        authors.Add(new Author
                        {
                            AuthorId = Convert.ToInt32(reader["AuthorId"]),
                            FullName = reader["FullName"].ToString(),
                            Biography = reader["Biography"] == DBNull.Value
                                ? string.Empty
                                : reader["Biography"].ToString()
                        });
                    }
                }
            }

            return authors;
        }

        public List<Book> GetBooks()
        {
            List<Book> books = new List<Book>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT BookId, CategoryId, ISBN, Title, Publisher, PublishYear
FROM Books
ORDER BY Title;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        books.Add(new Book
                        {
                            BookId = Convert.ToInt32(reader["BookId"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            ISBN = reader["ISBN"].ToString(),
                            Title = reader["Title"].ToString(),
                            Publisher = reader["Publisher"].ToString(),
                            PublishYear = Convert.ToInt32(reader["PublishYear"])
                        });
                    }
                }
            }

            return books;
        }

        public List<BookCopy> GetBookCopies()
        {
            List<BookCopy> copies = new List<BookCopy>();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = @"
SELECT CopyId, BookId, Barcode, ShelfLocation, Status
FROM BookCopies
ORDER BY Barcode;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BookCopyStatus status = ParseBookCopyStatus(reader["Status"].ToString());

                        copies.Add(new BookCopy
                        {
                            CopyId = Convert.ToInt32(reader["CopyId"]),
                            BookId = Convert.ToInt32(reader["BookId"]),
                            Barcode = reader["Barcode"].ToString(),
                            ShelfLocation = reader["ShelfLocation"].ToString(),
                            Status = status
                        });
                    }
                }
            }

            return copies;
        }

        public string GetCategoryName(int categoryId)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = "SELECT Name FROM Categories WHERE CategoryId = @CategoryId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CategoryId", categoryId);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return "Unknown";

                    return result.ToString();
                }
            }
        }

        public string GetBookTitle(int bookId)
        {
            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string sql = "SELECT Title FROM Books WHERE BookId = @BookId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BookId", bookId);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                        return "Unknown";

                    return result.ToString();
                }
            }
        }

        public ValidationResult AddCategory(Category category)
        {
            ValidationResult result = ValidateCategory(category);

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (CategoryNameExists(connection, category.Name, 0))
                {
                    result.AddError("Category name already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO Categories (Name, Description)
VALUES (@Name, @Description);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@Name", category.Name.Trim());
                    command.Parameters.AddWithValue("@Description", category.Description ?? string.Empty);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateCategory(Category category)
        {
            ValidationResult result = ValidateCategory(category);

            if (category.CategoryId <= 0)
                result.AddError("Invalid category.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (CategoryNameExists(connection, category.Name, category.CategoryId))
                {
                    result.AddError("Another category with the same name already exists.");
                    return result;
                }

                string sql = @"
UPDATE Categories
SET Name = @Name,
    Description = @Description
WHERE CategoryId = @CategoryId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CategoryId", category.CategoryId);
                    command.Parameters.AddWithValue("@Name", category.Name.Trim());
                    command.Parameters.AddWithValue("@Description", category.Description ?? string.Empty);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Category not found.");
                }
            }

            return result;
        }

        public ValidationResult DeleteCategory(int categoryId)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string usedSql = "SELECT COUNT(*) FROM Books WHERE CategoryId = @CategoryId;";

                using (SqlCommand usedCommand = new SqlCommand(usedSql, connection))
                {
                    usedCommand.Parameters.AddWithValue("@CategoryId", categoryId);

                    int usedCount = Convert.ToInt32(usedCommand.ExecuteScalar());

                    if (usedCount > 0)
                    {
                        result.AddError("Cannot delete category because it is used by books.");
                        return result;
                    }
                }

                string sql = "DELETE FROM Categories WHERE CategoryId = @CategoryId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CategoryId", categoryId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Category not found.");
                }
            }

            return result;
        }

        public ValidationResult AddAuthor(Author author)
        {
            ValidationResult result = ValidateAuthor(author);

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (AuthorNameExists(connection, author.FullName, 0))
                {
                    result.AddError("Author already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO Authors (FullName, Biography)
VALUES (@FullName, @Biography);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@FullName", author.FullName.Trim());
                    command.Parameters.AddWithValue("@Biography", author.Biography ?? string.Empty);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateAuthor(Author author)
        {
            ValidationResult result = ValidateAuthor(author);

            if (author.AuthorId <= 0)
                result.AddError("Invalid author.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (AuthorNameExists(connection, author.FullName, author.AuthorId))
                {
                    result.AddError("Another author with the same name already exists.");
                    return result;
                }

                string sql = @"
UPDATE Authors
SET FullName = @FullName,
    Biography = @Biography
WHERE AuthorId = @AuthorId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@AuthorId", author.AuthorId);
                    command.Parameters.AddWithValue("@FullName", author.FullName.Trim());
                    command.Parameters.AddWithValue("@Biography", author.Biography ?? string.Empty);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Author not found.");
                }
            }

            return result;
        }

        public ValidationResult DeleteAuthor(int authorId)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string usedSql = "SELECT COUNT(*) FROM BookAuthors WHERE AuthorId = @AuthorId;";

                using (SqlCommand usedCommand = new SqlCommand(usedSql, connection))
                {
                    usedCommand.Parameters.AddWithValue("@AuthorId", authorId);

                    int usedCount = Convert.ToInt32(usedCommand.ExecuteScalar());

                    if (usedCount > 0)
                    {
                        result.AddError("Cannot delete author because it is linked to books.");
                        return result;
                    }
                }

                string sql = "DELETE FROM Authors WHERE AuthorId = @AuthorId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@AuthorId", authorId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Author not found.");
                }
            }

            return result;
        }

        public ValidationResult AddBook(Book book)
        {
            ValidationResult result = ValidateBook(book);

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (BookIsbnExists(connection, book.ISBN, 0))
                {
                    result.AddError("ISBN already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO Books (CategoryId, ISBN, Title, Publisher, PublishYear)
VALUES (@CategoryId, @ISBN, @Title, @Publisher, @PublishYear);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CategoryId", book.CategoryId);
                    command.Parameters.AddWithValue("@ISBN", book.ISBN.Trim());
                    command.Parameters.AddWithValue("@Title", book.Title.Trim());
                    command.Parameters.AddWithValue("@Publisher", book.Publisher.Trim());
                    command.Parameters.AddWithValue("@PublishYear", book.PublishYear);

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateBook(Book book)
        {
            ValidationResult result = ValidateBook(book);

            if (book.BookId <= 0)
                result.AddError("Invalid book.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (BookIsbnExists(connection, book.ISBN, book.BookId))
                {
                    result.AddError("Another book with the same ISBN already exists.");
                    return result;
                }

                string sql = @"
UPDATE Books
SET CategoryId = @CategoryId,
    ISBN = @ISBN,
    Title = @Title,
    Publisher = @Publisher,
    PublishYear = @PublishYear
WHERE BookId = @BookId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BookId", book.BookId);
                    command.Parameters.AddWithValue("@CategoryId", book.CategoryId);
                    command.Parameters.AddWithValue("@ISBN", book.ISBN.Trim());
                    command.Parameters.AddWithValue("@Title", book.Title.Trim());
                    command.Parameters.AddWithValue("@Publisher", book.Publisher.Trim());
                    command.Parameters.AddWithValue("@PublishYear", book.PublishYear);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Book not found.");
                }
            }

            return result;
        }

        public ValidationResult DeleteBook(int bookId)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string usedSql = "SELECT COUNT(*) FROM BookCopies WHERE BookId = @BookId;";

                using (SqlCommand usedCommand = new SqlCommand(usedSql, connection))
                {
                    usedCommand.Parameters.AddWithValue("@BookId", bookId);

                    int usedCount = Convert.ToInt32(usedCommand.ExecuteScalar());

                    if (usedCount > 0)
                    {
                        result.AddError("Cannot delete book because it has physical copies.");
                        return result;
                    }
                }

                string sql = "DELETE FROM Books WHERE BookId = @BookId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BookId", bookId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Book not found.");
                }
            }

            return result;
        }

        public ValidationResult AddBookCopy(BookCopy copy)
        {
            ValidationResult result = ValidateBookCopy(copy, 0);

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (BarcodeExists(connection, copy.Barcode, 0))
                {
                    result.AddError("Barcode already exists.");
                    return result;
                }

                string sql = @"
INSERT INTO BookCopies (BookId, Barcode, ShelfLocation, Status)
VALUES (@BookId, @Barcode, @ShelfLocation, @Status);";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@BookId", copy.BookId);
                    command.Parameters.AddWithValue("@Barcode", copy.Barcode.Trim());
                    command.Parameters.AddWithValue("@ShelfLocation", copy.ShelfLocation.Trim());
                    command.Parameters.AddWithValue("@Status", copy.Status.ToString());

                    command.ExecuteNonQuery();
                }
            }

            return result;
        }

        public ValidationResult UpdateBookCopy(BookCopy copy)
        {
            ValidationResult result = ValidateBookCopy(copy, copy.CopyId);

            if (copy.CopyId <= 0)
                result.AddError("Invalid book copy.");

            if (!result.IsValid)
                return result;

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                if (BarcodeExists(connection, copy.Barcode, copy.CopyId))
                {
                    result.AddError("Barcode already exists.");
                    return result;
                }

                string sql = @"
UPDATE BookCopies
SET BookId = @BookId,
    Barcode = @Barcode,
    ShelfLocation = @ShelfLocation,
    Status = @Status
WHERE CopyId = @CopyId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CopyId", copy.CopyId);
                    command.Parameters.AddWithValue("@BookId", copy.BookId);
                    command.Parameters.AddWithValue("@Barcode", copy.Barcode.Trim());
                    command.Parameters.AddWithValue("@ShelfLocation", copy.ShelfLocation.Trim());
                    command.Parameters.AddWithValue("@Status", copy.Status.ToString());

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Book copy not found.");
                }
            }

            return result;
        }

        public ValidationResult DeleteBookCopy(int copyId)
        {
            ValidationResult result = new ValidationResult();

            using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
            {
                connection.Open();

                string activeLoanSql = @"
SELECT COUNT(*)
FROM Loans
WHERE CopyId = @CopyId AND Status = N'Active';";

                using (SqlCommand activeLoanCommand = new SqlCommand(activeLoanSql, connection))
                {
                    activeLoanCommand.Parameters.AddWithValue("@CopyId", copyId);

                    int activeLoans = Convert.ToInt32(activeLoanCommand.ExecuteScalar());

                    if (activeLoans > 0)
                    {
                        result.AddError("Cannot delete copy because it has an active loan.");
                        return result;
                    }
                }

                string sql = "DELETE FROM BookCopies WHERE CopyId = @CopyId;";

                using (SqlCommand command = new SqlCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@CopyId", copyId);

                    int affected = command.ExecuteNonQuery();

                    if (affected == 0)
                        result.AddError("Book copy not found.");
                }
            }

            return result;
        }

        private ValidationResult ValidateCategory(Category category)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, category.Name, "Category name");

            return result;
        }

        private ValidationResult ValidateAuthor(Author author)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, author.FullName, "Author full name");

            return result;
        }

        private ValidationResult ValidateBook(Book book)
        {
            ValidationResult result = new ValidationResult();

            Guard.Required(result, book.ISBN, "ISBN");
            Guard.Required(result, book.Title, "Title");
            Guard.Required(result, book.Publisher, "Publisher");
            Guard.Positive(result, book.PublishYear, "Publish year");
            Guard.Positive(result, book.CategoryId, "Category");

            return result;
        }

        private ValidationResult ValidateBookCopy(BookCopy copy, int currentCopyId)
        {
            if (currentCopyId < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentCopyId), currentCopyId, $"'{nameof(currentCopyId)}' cannot be negative");
            }

            ValidationResult result = new ValidationResult();

            Guard.Positive(result, copy.BookId, "Book");
            Guard.Required(result, copy.Barcode, "Barcode");
            Guard.Required(result, copy.ShelfLocation, "Shelf location");

            return result;
        }

        private bool CategoryNameExists(SqlConnection connection, string name, int currentCategoryId)
        {
            string sql = @"
SELECT COUNT(*)
FROM Categories
WHERE LOWER(Name) = LOWER(@Name)
AND CategoryId <> @CurrentCategoryId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Name", name.Trim());
                command.Parameters.AddWithValue("@CurrentCategoryId", currentCategoryId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private bool AuthorNameExists(SqlConnection connection, string name, int currentAuthorId)
        {
            string sql = @"
SELECT COUNT(*)
FROM Authors
WHERE LOWER(FullName) = LOWER(@FullName)
AND AuthorId <> @CurrentAuthorId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@FullName", name.Trim());
                command.Parameters.AddWithValue("@CurrentAuthorId", currentAuthorId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private bool BookIsbnExists(SqlConnection connection, string isbn, int currentBookId)
        {
            string sql = @"
SELECT COUNT(*)
FROM Books
WHERE ISBN = @ISBN
AND BookId <> @CurrentBookId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@ISBN", isbn.Trim());
                command.Parameters.AddWithValue("@CurrentBookId", currentBookId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private bool BarcodeExists(SqlConnection connection, string barcode, int currentCopyId)
        {
            string sql = @"
SELECT COUNT(*)
FROM BookCopies
WHERE LOWER(Barcode) = LOWER(@Barcode)
AND CopyId <> @CurrentCopyId;";

            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@Barcode", barcode.Trim());
                command.Parameters.AddWithValue("@CurrentCopyId", currentCopyId);

                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        private BookCopyStatus ParseBookCopyStatus(string status)
        {

            if (Enum.TryParse(status, out BookCopyStatus parsed))
                return parsed;

            return BookCopyStatus.Available;
        }
    }
}