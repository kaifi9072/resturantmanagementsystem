using System.Data.SqlClient;

namespace ResturantManagement
{
    public class DatabaseConnection
    {
        private static string connectionString =
            @"Data Source=DESKTOP-JG70CIF;Initial Catalog=RestaurantManagementDB;Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}