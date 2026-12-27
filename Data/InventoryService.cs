
using Microsoft.Data.SqlClient;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class InventoryService
    {
        private readonly Database _database;

        public InventoryService(Database database)
        {
            _database = database;
        }

        // GET ALL INVENTORY
        public async Task<List<Inventory>> GetInventory()
        {
            var list = new List<Inventory>();

            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    InventoryId,
                    ProductName,
                    Quantity,
                    ProductType,
                    LastUpdated
                FROM Inventory
                ORDER BY InventoryId DESC";

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Inventory
                {
                    InventoryId = reader.GetInt32(0),
                    ProductName = reader.GetString(1),
                    Quantity = reader.GetDecimal(2),
                    ProductType = reader.GetString(3),
                    LastUpdated = reader.GetDateTime(4)
                });
            }

            return list;
        }

        // ADD INVENTORY
        public async Task AddInventory(Inventory item)
        {
            ValidateInventory(item);

            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Inventory
                (
                    ProductName,
                    Quantity,
                    ProductType,
                    LastUpdated
                )
                VALUES
                (
                    @ProductName,
                    @Quantity,
                    @ProductType,
                    @LastUpdated
                )";

            using SqlCommand command = new(query, connection);

            AddParameters(command, item);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows != 1)
            {
                throw new InvalidOperationException(
                    "Inventory record could not be created.");
            }
        }

        // UPDATE INVENTORY
        public async Task UpdateInventory(Inventory item)
        {
            ValidateInventory(item);

            if (item.InventoryId <= 0)
            {
                throw new ArgumentException("Invalid inventory ID.");
            }

            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Inventory
                SET
                    ProductName = @ProductName,
                    Quantity = @Quantity,
                    ProductType = @ProductType,
                    LastUpdated = @LastUpdated
                WHERE InventoryId = @InventoryId";

            using SqlCommand command = new(query, connection);

            AddParameters(command, item);

            command.Parameters.AddWithValue(
                "@InventoryId",
                item.InventoryId);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Inventory record was not found.");
            }
        }

        // DELETE INVENTORY
        public async Task DeleteInventory(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid inventory ID.");
            }

            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM Inventory
                WHERE InventoryId = @InventoryId";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@InventoryId", id);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Inventory record was not found.");
            }
        }

        // VALIDATION
        private static void ValidateInventory(Inventory item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (string.IsNullOrWhiteSpace(item.ProductName))
            {
                throw new ArgumentException(
                    "Product name is required.");
            }

            if (string.IsNullOrWhiteSpace(item.ProductType))
            {
                throw new ArgumentException(
                    "Product type is required.");
            }

            if (item.Quantity < 0)
            {
                throw new ArgumentException(
                    "Inventory quantity cannot be negative.");
            }
        }

        // SQL PARAMETERS
        private static void AddParameters(
            SqlCommand command,
            Inventory item)
        {
            command.Parameters.AddWithValue(
                "@ProductName",
                item.ProductName.Trim());

            command.Parameters.AddWithValue(
                "@Quantity",
                item.Quantity);

            command.Parameters.AddWithValue(
                "@ProductType",
                item.ProductType.Trim());

            command.Parameters.AddWithValue(
                "@LastUpdated",
                DateTime.Today);
        }
    }
}
