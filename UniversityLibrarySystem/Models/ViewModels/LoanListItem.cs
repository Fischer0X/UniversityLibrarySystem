using System;

namespace UniversityLibrarySystem.Models.ViewModels
{
    public class LoanListItem
    {
        public int LoanId { get; set; }

        public int MemberId { get; set; }

        public string MemberName { get; set; }

        public int CopyId { get; set; }

        public string BookTitle { get; set; }

        public string Barcode { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public string Status { get; set; }

        public decimal EstimatedFine { get; set; }

        public LoanListItem()
        {
            MemberName = string.Empty;
            BookTitle = string.Empty;
            Barcode = string.Empty;
            Status = string.Empty;
        }
    }
}