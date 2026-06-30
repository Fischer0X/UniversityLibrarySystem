namespace UniversityLibrarySystem.Models
{
    public class AppSettings
    {
        public int DefaultBorrowDays { get; set; }

        public decimal FinePerDay { get; set; }

        public int MaxBorrowedBooks { get; set; }

        public int ReservationExpiryDays { get; set; }

        public AppSettings()
        {
            DefaultBorrowDays = 14;
            FinePerDay = 1.00m;
            MaxBorrowedBooks = 3;
            ReservationExpiryDays = 7;
        }
    }
}