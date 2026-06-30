using System;
using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }

        public int MemberId { get; set; }

        public int BookId { get; set; }

        public DateTime ReservedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public ReservationStatus Status { get; set; }

        public Reservation()
        {
            ReservedAt = DateTime.Now;
            ExpiresAt = DateTime.Now.AddDays(7);
            Status = ReservationStatus.Pending;
        }

        public void Confirm()
        {
            Status = ReservationStatus.Confirmed;
        }

        public void Cancel()
        {
            Status = ReservationStatus.Cancelled;
        }

        public void Expire()
        {
            Status = ReservationStatus.Expired;
        }
    }
}