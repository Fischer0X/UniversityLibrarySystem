using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;

namespace UniversityLibrarySystem.Data
{
    public static class SqlConnectionFactory
    {
        public static readonly string DatabaseName = "UniversityLibrarySystemDb";

        public static readonly string MasterConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=master;Integrated Security=True;TrustServerCertificate=True;";

        public static readonly string AppConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=UniversityLibrarySystemDb;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(AppConnectionString);
        }

        public static SqlConnection CreateMasterConnection()
        {
            return new SqlConnection(MasterConnectionString);
        }
    }
}