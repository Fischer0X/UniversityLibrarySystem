using System;
using UniversityLibrarySystem.Models.Enums;

namespace UniversityLibrarySystem.Models
{
    public class Member
    {
        public int MemberId { get; set; }

        public int? UserId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public MemberStatus Status { get; set; }

        public int BorrowingLimit { get; set; }

        public DateTime CreatedAt { get; set; }

        public Member()
        {
            FullName = string.Empty;
            Email = string.Empty;
            Phone = string.Empty;
            Status = MemberStatus.Active;
            BorrowingLimit = 3;
            CreatedAt = DateTime.Now;
        }

        public bool CanBorrow(int activeLoansCount)
        {
            return Status == MemberStatus.Active && activeLoansCount < BorrowingLimit;
        }

        public bool CanReserve()
        {
            return Status == MemberStatus.Active;
        }
    }
}