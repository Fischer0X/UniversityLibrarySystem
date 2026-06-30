namespace UniversityLibrarySystem.Models.ViewModels
{
    public class FineListItem
    {
        public int FineId { get; set; }

        public int LoanId { get; set; }

        public string MemberName { get; set; }

        public string BookTitle { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }

        public FineListItem()
        {
            MemberName = string.Empty;
            BookTitle = string.Empty;
            Status = string.Empty;
        }
    }
}