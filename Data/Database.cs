
using Microsoft.Data.SqlClient;

namespace Petroflow.Data
{
    public class Database
    {
        private readonly string connectionString;

        public Database(IConfiguration configuration)
        {
            connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Database connection string is missing."
                );
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
