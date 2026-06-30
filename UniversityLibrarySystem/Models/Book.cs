using System.Collections.Generic;
using System.Linq;
using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class Book
    {
        public int BookId { get; set; }

        public int CategoryId { get; set; }

        public string ISBN { get; set; }

        public string Title { get; set; }

        public string Publisher { get; set; }

        public int PublishYear { get; set; }

        public Book()
        {
            ISBN = string.Empty;
            Title = string.Empty;
            Publisher = string.Empty;
        }

        public int AvailableCopies(IEnumerable<BookCopy> copies)
        {
            return copies.Count(copy =>
                copy.BookId == BookId &&
                copy.Status == BookCopyStatus.Available
            );
        }
    }
}