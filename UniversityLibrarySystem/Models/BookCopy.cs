using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class BookCopy
    {
        public int CopyId { get; set; }

        public int BookId { get; set; }

        public string Barcode { get; set; }

        public string ShelfLocation { get; set; }

        public BookCopyStatus Status { get; set; }

        public BookCopy()
        {
            Barcode = string.Empty;
            ShelfLocation = string.Empty;
            Status = BookCopyStatus.Available;
        }

        public void MarkBorrowed()
        {
            Status = BookCopyStatus.Borrowed;
        }

        public void MarkAvailable()
        {
            Status = BookCopyStatus.Available;
        }
    }
}