using System;

namespace UniversityLibrarySystem.Models
{
    public class ErrorLog
    {
        public int ErrorLogId { get; set; }

        public string Source { get; set; }

        public string Message { get; set; }

        public string StackTrace { get; set; }

        public string UserName { get; set; }

        public DateTime CreatedAt { get; set; }

        public ErrorLog()
        {
            Source = string.Empty;
            Message = string.Empty;
            StackTrace = string.Empty;
            UserName = string.Empty;
            CreatedAt = DateTime.Now;
        }
    }
}