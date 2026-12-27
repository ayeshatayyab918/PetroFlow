
using Microsoft.Data.SqlClient;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class CustomerService
    {
        private readonly Database _database;

        public CustomerService(Database database)
        {
            _database = database;
        }

        public async Task<List<Customer>> GetCustomers()
        {
            var customers = new List<Customer>();

            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"SELECT CustomerId, CustomerName,
                             ContactNumber, Address
                             FROM Customers ORDER BY CustomerId DESC";

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                customers.Add(new Customer
                {
                    CustomerId = reader.GetInt32(0),
                    CustomerName = reader.GetString(1),
                    ContactNumber = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    Address = reader.IsDBNull(3) ? "" : reader.GetString(3)
                });
            }

            return customers;
        }

        public async Task AddCustomer(Customer customer)
        {
            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"INSERT INTO Customers
                             (CustomerName, ContactNumber, Address)
                             VALUES (@Name, @Contact, @Address)";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@Name", customer.CustomerName);
            command.Parameters.AddWithValue("@Contact", customer.ContactNumber);
            command.Parameters.AddWithValue("@Address", customer.Address);

            await command.ExecuteNonQueryAsync();
        }

        public async Task UpdateCustomer(Customer customer)
        {
            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = @"UPDATE Customers
                             SET CustomerName = @Name,
                                 ContactNumber = @Contact,
                                 Address = @Address
                             WHERE CustomerId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@Id", customer.CustomerId);
            command.Parameters.AddWithValue("@Name", customer.CustomerName);
            command.Parameters.AddWithValue("@Contact", customer.ContactNumber);
            command.Parameters.AddWithValue("@Address", customer.Address);

            await command.ExecuteNonQueryAsync();
        }

        public async Task DeleteCustomer(int id)
        {
            using SqlConnection connection = _database.GetConnection();
            await connection.OpenAsync();

            string query = "DELETE FROM Customers WHERE CustomerId = @Id";

            using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@Id", id);

            await command.ExecuteNonQueryAsync();
        }
    }
}
