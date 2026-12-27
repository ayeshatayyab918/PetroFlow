
using Microsoft.Data.SqlClient;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class SupplierService
    {
        private readonly Database database;

        public SupplierService(Database database)
        {
            this.database = database;
        }

        // GET ALL SUPPLIERS
        public async Task<List<Supplier>> GetSuppliers()
        {
            List<Supplier> suppliers = new();

            using SqlConnection connection = database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                SELECT SupplierId, SupplierName, ContactNumber, Address
                FROM Suppliers
                ORDER BY SupplierId DESC";

            using SqlCommand command = new(query, connection);

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                suppliers.Add(new Supplier
                {
                    SupplierId = reader.GetInt32(
                        reader.GetOrdinal("SupplierId")),

                    SupplierName = reader["SupplierName"] as string ?? "",

                    ContactNumber = reader["ContactNumber"] as string ?? "",

                    Address = reader["Address"] as string ?? ""
                });
            }

            return suppliers;
        }

        // ADD SUPPLIER
        public async Task AddSupplier(Supplier supplier)
        {
            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
            {
                throw new ArgumentException(
                    "Supplier name is required.");
            }

            using SqlConnection connection = database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                INSERT INTO Suppliers
                    (SupplierName, ContactNumber, Address)
                VALUES
                    (@Name, @Contact, @Address)";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue(
                "@Name", supplier.SupplierName.Trim());

            command.Parameters.AddWithValue(
                "@Contact", supplier.ContactNumber ?? "");

            command.Parameters.AddWithValue(
                "@Address", supplier.Address ?? "");

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Supplier could not be registered.");
            }
        }

        // UPDATE SUPPLIER
        public async Task UpdateSupplier(Supplier supplier)
        {
            if (supplier.SupplierId <= 0)
            {
                throw new ArgumentException(
                    "Invalid supplier reference.");
            }

            if (string.IsNullOrWhiteSpace(supplier.SupplierName))
            {
                throw new ArgumentException(
                    "Supplier name is required.");
            }

            using SqlConnection connection = database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                UPDATE Suppliers
                SET
                    SupplierName = @Name,
                    ContactNumber = @Contact,
                    Address = @Address
                WHERE SupplierId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue(
                "@Id", supplier.SupplierId);

            command.Parameters.AddWithValue(
                "@Name", supplier.SupplierName.Trim());

            command.Parameters.AddWithValue(
                "@Contact", supplier.ContactNumber ?? "");

            command.Parameters.AddWithValue(
                "@Address", supplier.Address ?? "");

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Supplier record was not found or could not be updated.");
            }
        }

        // DELETE SUPPLIER
        public async Task DeleteSupplier(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(
                    "Invalid supplier reference.");
            }

            using SqlConnection connection = database.GetConnection();

            await connection.OpenAsync();

            string query = @"
                DELETE FROM Suppliers
                WHERE SupplierId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Supplier record was not found.");
            }
        }
    }
}
