using System;

namespace UniversityLibrarySystem.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }

        public int MemberId { get; set; }

        public string Message { get; set; }

        public string Type { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? SentAt { get; set; }

        public Notification()
        {
            Message = string.Empty;
            Type = string.Empty;
            CreatedAt = DateTime.Now;
        }

        public void Send()
        {
            SentAt = DateTime.Now;
        }
    }
}