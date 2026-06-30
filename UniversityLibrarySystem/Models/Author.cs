namespace UniversityLibrarySystem.Models
{
    public class Author
    {
        public int AuthorId { get; set; }

        public string FullName { get; set; }

        public string Biography { get; set; }

        public Author()
        {
            FullName = string.Empty;
            Biography = string.Empty;
        }
    }
}