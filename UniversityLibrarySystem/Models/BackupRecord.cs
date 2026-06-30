using System;

namespace UniversityLibrarySystem.Models
{
    public class BackupRecord
    {
        public int BackupId { get; set; }

        public string BackupPath { get; set; }

        public string FileName { get; set; }

        public DateTime CreatedAt { get; set; }

        public string CreatedBy { get; set; }

        public string Status { get; set; }

        public BackupRecord()
        {
            BackupPath = string.Empty;
            FileName = string.Empty;
            CreatedBy = string.Empty;
            Status = "Completed";
            CreatedAt = DateTime.Now;
        }
    }
}