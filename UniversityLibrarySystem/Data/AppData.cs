namespace UniversityLibrarySystem.Data
{
    public static class AppData
    {
        private static readonly InMemoryLibraryData _data = new InMemoryLibraryData();

        public static InMemoryLibraryData Current
        {
            get
            {
                return _data;
            }
        }
    }
}