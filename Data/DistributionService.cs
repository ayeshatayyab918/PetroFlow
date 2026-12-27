
using Microsoft.Data.SqlClient;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class DistributionService
    {
        private readonly Database database;

        public DistributionService(Database database)
        {
            this.database = database;
        }

        public List<DistributionOrder> GetOrders()
        {
            List<DistributionOrder> orders = new();

            using SqlConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                SELECT d.DistributionOrderId, d.CustomerId,
                       c.CustomerName, d.ProductName, d.Quantity,
                       d.OrderDate, d.DeliveryDate, d.Status
                FROM DistributionOrders d
                INNER JOIN Customers c
                    ON d.CustomerId = c.CustomerId
                ORDER BY d.DistributionOrderId DESC";

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                orders.Add(new DistributionOrder
                {
                    DistributionOrderId = reader.GetInt32(0),
                    CustomerId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    ProductName = reader.GetString(3),
                    Quantity = reader.GetDecimal(4),
                    OrderDate = reader.GetDateTime(5),
                    DeliveryDate = reader.GetDateTime(6),
                    Status = reader.GetString(7)
                });
            }

            return orders;
        }

        public void AddOrder(DistributionOrder order)
        {
            using SqlConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                INSERT INTO DistributionOrders
                (CustomerId, ProductName, Quantity,
                 OrderDate, DeliveryDate, Status)
                VALUES
                (@CustomerId, @ProductName, @Quantity,
                 @OrderDate, @DeliveryDate, @Status)";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@CustomerId", order.CustomerId);
            command.Parameters.AddWithValue("@ProductName", order.ProductName);
            command.Parameters.AddWithValue("@Quantity", order.Quantity);
            command.Parameters.AddWithValue("@OrderDate", order.OrderDate);
            command.Parameters.AddWithValue("@DeliveryDate", order.DeliveryDate);
            command.Parameters.AddWithValue("@Status", order.Status);

            command.ExecuteNonQuery();
        }

        public void UpdateOrder(DistributionOrder order)
        {
            using SqlConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                UPDATE DistributionOrders
                SET CustomerId = @CustomerId,
                    ProductName = @ProductName,
                    Quantity = @Quantity,
                    OrderDate = @OrderDate,
                    DeliveryDate = @DeliveryDate,
                    Status = @Status
                WHERE DistributionOrderId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@Id", order.DistributionOrderId);
            command.Parameters.AddWithValue("@CustomerId", order.CustomerId);
            command.Parameters.AddWithValue("@ProductName", order.ProductName);
            command.Parameters.AddWithValue("@Quantity", order.Quantity);
            command.Parameters.AddWithValue("@OrderDate", order.OrderDate);
            command.Parameters.AddWithValue("@DeliveryDate", order.DeliveryDate);
            command.Parameters.AddWithValue("@Status", order.Status);

            command.ExecuteNonQuery();
        }

        public void DeleteOrder(int id)
        {
            using SqlConnection connection = database.GetConnection();
            connection.Open();

            string query = @"
                DELETE FROM DistributionOrders
                WHERE DistributionOrderId = @Id";

            using SqlCommand command = new(query, connection);
            command.Parameters.AddWithValue("@Id", id);
            command.ExecuteNonQuery();
        }
    }
}
