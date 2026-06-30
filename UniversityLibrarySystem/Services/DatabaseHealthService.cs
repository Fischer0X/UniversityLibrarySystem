using System;
using UniversityLibrarySystem.Data;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlCommand = Microsoft.Data.SqlClient.SqlCommand;

namespace UniversityLibrarySystem.Services
{
    public class DatabaseHealthService
    {
        public bool CanConnect(out string message)
        {
            message = string.Empty;

            try
            {
                using (SqlConnection connection = SqlConnectionFactory.CreateConnection())
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SELECT 1;", connection))
                    {
                        object result = command.ExecuteScalar();

                        if (result != null && Convert.ToInt32(result) == 1)
                        {
                            message = "Database connection is healthy.";
                            return true;
                        }
                    }
                }

                message = "Database connection test failed.";
                return false;
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return false;
            }
        }
    }
}