namespace UniversityLibrarySystem.Models
{
    public class Librarian
    {
        public int LibrarianId { get; set; }

        public int UserId { get; set; }

        public string EmployeeNo { get; set; }

        public string FullName { get; set; }

        public Librarian()
        {
            EmployeeNo = string.Empty;
            FullName = string.Empty;
        }

        public bool CanIssueLoan()
        {
            return true;
        }
    }
}