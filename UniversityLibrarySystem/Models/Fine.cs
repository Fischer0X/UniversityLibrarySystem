using System;
using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class Fine
    {
        public int FineId { get; set; }

        public int LoanId { get; set; }

        public decimal Amount { get; set; }

        public FineStatus Status { get; set; }

        public DateTime? PaidAt { get; set; }

        public Fine()
        {
            Status = FineStatus.Unpaid;
        }

        public void Pay()
        {
            Status = FineStatus.Paid;
            PaidAt = DateTime.Now;
        }

        public void Waive()
        {
            Status = FineStatus.Waived;
            PaidAt = null;
        }
    }
}