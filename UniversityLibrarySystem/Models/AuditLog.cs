using System;

namespace UniversityLibrarySystem.Models
{
    public class AuditLog
    {
        public int LogId { get; set; }

        public int UserId { get; set; }

        public string Action { get; set; }

        public string EntityName { get; set; }

        public int EntityId { get; set; }

        public DateTime CreatedAt { get; set; }

        public AuditLog()
        {
            Action = string.Empty;
            EntityName = string.Empty;
            CreatedAt = DateTime.Now;
        }
    }
}