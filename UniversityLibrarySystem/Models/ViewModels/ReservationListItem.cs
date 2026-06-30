using System;

namespace UniversityLibrarySystem.Models.ViewModels
{
    public class ReservationListItem
    {
        public int ReservationId { get; set; }

        public int MemberId { get; set; }

        public string MemberName { get; set; }

        public int BookId { get; set; }

        public string BookTitle { get; set; }

        public DateTime ReservedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public string Status { get; set; }

        public ReservationListItem()
        {
            MemberName = string.Empty;
            BookTitle = string.Empty;
            Status = string.Empty;
        }
    }
}