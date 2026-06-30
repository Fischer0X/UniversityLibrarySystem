using System;
using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class Loan
    {
        public int LoanId { get; set; }

        public int MemberId { get; set; }

        public int CopyId { get; set; }

        public int LibrarianId { get; set; }

        public DateTime IssueDate { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public LoanStatus Status { get; set; }

        public Loan()
        {
            IssueDate = DateTime.Today;
            DueDate = DateTime.Today.AddDays(14);
            Status = LoanStatus.Active;
        }

        public bool IsOverdue(DateTime currentDate)
        {
            return Status == LoanStatus.Active && currentDate.Date > DueDate.Date;
        }

        public decimal CalculateFine(DateTime returnDate, decimal finePerDay)
        {
            if (returnDate.Date <= DueDate.Date)
                return 0m;

            int overdueDays = (returnDate.Date - DueDate.Date).Days;

            return overdueDays * finePerDay;
        }

        public void Close(DateTime returnDate)
        {
            ReturnDate = returnDate;
            Status = LoanStatus.Returned;
        }
    }
}