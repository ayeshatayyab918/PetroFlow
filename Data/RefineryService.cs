
using Microsoft.Data.SqlClient;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class RefineryService
    {
        private readonly Database database;

        public RefineryService(Database database)
        {
            this.database = database;
        }

        public async Task<List<Refinery>> GetRefineries()
        {
            List<Refinery> refineries = new();

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = "SELECT RefineryId, RefineryName, Location, ProcessingCapacity FROM Refineries";

            using SqlCommand command = new SqlCommand(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                refineries.Add(new Refinery
                {
                    RefineryId = reader.GetInt32(0),
                    RefineryName = reader.GetString(1),
                    Location = reader.GetString(2),
                    ProcessingCapacity = reader.GetDecimal(3)
                });
            }

            return refineries;
        }

        public async Task AddRefinery(Refinery refinery)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Refineries
                (RefineryName, Location, ProcessingCapacity)
                VALUES (@Name, @Location, @Capacity)";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Name", refinery.RefineryName);
            command.Parameters.AddWithValue("@Location", refinery.Location);
            command.Parameters.AddWithValue("@Capacity", refinery.ProcessingCapacity);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateRefinery(Refinery refinery)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Refineries
                SET RefineryName = @Name,
                    Location = @Location,
                    ProcessingCapacity = @Capacity
                WHERE RefineryId = @Id";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", refinery.RefineryId);
            command.Parameters.AddWithValue("@Name", refinery.RefineryName);
            command.Parameters.AddWithValue("@Location", refinery.Location);
            command.Parameters.AddWithValue("@Capacity", refinery.ProcessingCapacity);

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteRefinery(int id)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM Refineries WHERE RefineryId = @Id";

            using SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await command.ExecuteNonQueryAsync();
        }
    }
}
