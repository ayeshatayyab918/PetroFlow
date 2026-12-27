
using Microsoft.Data.SqlClient;
using Petroflow.Models;
using System.Data;

namespace Petroflow.Data
{
    public class ProcurementService
    {
        private readonly Database database;

        public ProcurementService(Database database)
        {
            this.database = database;
        }

        // READ: Get all procurement records
        public async Task<List<Procurement>> GetProcurements()
        {
            List<Procurement> records = new();

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    p.ProcurementId,
                    p.SupplierId,
                    s.SupplierName,
                    p.ProductName,
                    p.Quantity,
                    p.PricePerUnit,
                    p.OrderDate,
                    p.Status
                FROM Procurement p
                INNER JOIN Suppliers s
                    ON p.SupplierId = s.SupplierId
                ORDER BY p.ProcurementId DESC";

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                records.Add(new Procurement
                {
                    ProcurementId = reader.GetInt32(0),
                    SupplierId = reader.GetInt32(1),
                    SupplierName = reader.GetString(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetDecimal(4),
                    PricePerUnit = reader.GetDecimal(5),
                    OrderDate = reader.GetDateTime(6),
                    Status = reader.GetString(7)
                });
            }

            return records;
        }

        // CREATE: Add procurement
        public async Task AddProcurement(Procurement item)
        {
            ValidateProcurement(item);

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Procurement
                (
                    SupplierId,
                    ProductName,
                    Quantity,
                    PricePerUnit,
                    OrderDate,
                    Status
                )
                VALUES
                (
                    @SupplierId,
                    @ProductName,
                    @Quantity,
                    @PricePerUnit,
                    @OrderDate,
                    @Status
                )";

            using SqlCommand command = new(query, connection);

            AddParameters(command, item);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows != 1)
            {
                throw new InvalidOperationException(
                    "Purchase order could not be created.");
            }
        }

        // UPDATE: Edit procurement
        public async Task UpdateProcurement(Procurement item)
        {
            ValidateProcurement(item);

            if (item.ProcurementId <= 0)
            {
                throw new ArgumentException("Invalid procurement ID.");
            }

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Procurement
                SET
                    SupplierId = @SupplierId,
                    ProductName = @ProductName,
                    Quantity = @Quantity,
                    PricePerUnit = @PricePerUnit,
                    OrderDate = @OrderDate,
                    Status = @Status
                WHERE ProcurementId = @Id";

            using SqlCommand command = new(query, connection);

            AddParameters(command, item);
            command.Parameters.Add("@Id", SqlDbType.Int).Value =
                item.ProcurementId;

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Purchase order was not found.");
            }
        }

        // DELETE: Remove procurement
        public async Task DeleteProcurement(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid procurement ID.");
            }

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM Procurement
                WHERE ProcurementId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Purchase order was not found.");
            }
        }

        // VALIDATION
        private static void ValidateProcurement(Procurement item)
        {
            if (item == null)
            {
                throw new ArgumentNullException(nameof(item));
            }

            if (item.SupplierId <= 0)
            {
                throw new ArgumentException("Please select a valid supplier.");
            }

            if (string.IsNullOrWhiteSpace(item.ProductName))
            {
                throw new ArgumentException("Product name is required.");
            }

            if (item.ProductName.Trim().Length > 50)
            {
                throw new ArgumentException(
                    "Product name cannot exceed 50 characters.");
            }

            if (item.Quantity <= 0)
            {
                throw new ArgumentException(
                    "Quantity must be greater than zero.");
            }

            if (item.PricePerUnit <= 0)
            {
                throw new ArgumentException(
                    "Price per unit must be greater than zero.");
            }

            if (item.OrderDate.Date > DateTime.Today)
            {
                throw new ArgumentException(
                    "Order date cannot be in the future.");
            }

            string[] validStatuses =
            {
                "Pending",
                "Approved",
                "Completed",
                "Cancelled"
            };

            if (!validStatuses.Contains(item.Status))
            {
                throw new ArgumentException("Invalid procurement status.");
            }
        }

        // SQL PARAMETERS
        private static void AddParameters(
            SqlCommand command,
            Procurement item)
        {
            command.Parameters.Add("@SupplierId", SqlDbType.Int).Value =
                item.SupplierId;

            command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 50).Value =
                item.ProductName.Trim();

            command.Parameters.Add("@Quantity", SqlDbType.Decimal).Value =
                item.Quantity;

            command.Parameters["@Quantity"].Precision = 18;
            command.Parameters["@Quantity"].Scale = 2;

            command.Parameters.Add("@PricePerUnit", SqlDbType.Decimal).Value =
                item.PricePerUnit;

            command.Parameters["@PricePerUnit"].Precision = 18;
            command.Parameters["@PricePerUnit"].Scale = 2;

            command.Parameters.Add("@OrderDate", SqlDbType.Date).Value =
                item.OrderDate.Date;

            command.Parameters.Add("@Status", SqlDbType.NVarChar, 30).Value =
                item.Status;
        }
    }
}
