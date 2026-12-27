using Microsoft.Data.SqlClient;
using System.Data;
using Petroflow.Models;


namespace Petroflow.Data
{
    public class ShipmentService
    {
        private readonly Database database;

        public ShipmentService(Database database)
        {
            this.database = database;
        }

        // GET ALL SHIPMENTS
        public async Task<List<Shipment>> GetShipments()
        {
            List<Shipment> shipments = new();

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    s.ShipmentId,
                    s.ProcurementId,
                    p.ProductName,
                    s.TransportType,
                    s.Origin,
                    s.Destination,
                    s.DispatchDate,
                    s.ExpectedDeliveryDate,
                    s.DeliveryStatus
                FROM Shipments s
                INNER JOIN Procurement p
                    ON s.ProcurementId = p.ProcurementId
                ORDER BY s.ShipmentId DESC";

            using SqlCommand command = new(query, connection);
            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                shipments.Add(new Shipment
                {
                    ShipmentId = reader.GetInt32(0),
                    ProcurementId = reader.GetInt32(1),
                    ProcurementName = reader.GetString(2),
                    TransportType = reader.GetString(3),
                    Origin = reader.GetString(4),
                    Destination = reader.GetString(5),
                    DispatchDate = reader.GetDateTime(6),
                    ExpectedDeliveryDate = reader.GetDateTime(7),
                    DeliveryStatus = reader.GetString(8)
                });
            }

            return shipments;
        }

        // ADD SHIPMENT
        public async Task AddShipment(Shipment shipment)
        {
            ValidateShipment(shipment);

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO Shipments
                (
                    ProcurementId,
                    TransportType,
                    Origin,
                    Destination,
                    DispatchDate,
                    ExpectedDeliveryDate,
                    DeliveryStatus
                )
                VALUES
                (
                    @ProcurementId,
                    @TransportType,
                    @Origin,
                    @Destination,
                    @DispatchDate,
                    @ExpectedDeliveryDate,
                    @DeliveryStatus
                )";

            using SqlCommand command = new(query, connection);

            AddParameters(command, shipment);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows != 1)
            {
                throw new InvalidOperationException(
                    "Shipment could not be registered.");
            }
        }

        // UPDATE SHIPMENT
        public async Task UpdateShipment(Shipment shipment)
        {
            ValidateShipment(shipment);

            if (shipment.ShipmentId <= 0)
            {
                throw new ArgumentException("Invalid shipment ID.");
            }

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE Shipments
                SET
                    ProcurementId = @ProcurementId,
                    TransportType = @TransportType,
                    Origin = @Origin,
                    Destination = @Destination,
                    DispatchDate = @DispatchDate,
                    ExpectedDeliveryDate = @ExpectedDeliveryDate,
                    DeliveryStatus = @DeliveryStatus
                WHERE ShipmentId = @ShipmentId";

            using SqlCommand command = new(query, connection);

            AddParameters(command, shipment);

            command.Parameters.AddWithValue(
                "@ShipmentId",
                shipment.ShipmentId);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Shipment record was not found.");
            }
        }

        // DELETE SHIPMENT
        public async Task DeleteShipment(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid shipment ID.");
            }

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM Shipments
                WHERE ShipmentId = @Id";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            int rows = await command.ExecuteNonQueryAsync();

            if (rows == 0)
            {
                throw new InvalidOperationException(
                    "Shipment record was not found.");
            }
        }

        // VALIDATION
        private static void ValidateShipment(Shipment shipment)
        {
            if (shipment == null)
            {
                throw new ArgumentNullException(nameof(shipment));
            }

            if (shipment.ProcurementId <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid procurement record.");
            }

            if (string.IsNullOrWhiteSpace(shipment.TransportType))
            {
                throw new ArgumentException(
                    "Transport type is required.");
            }

            string[] validTransportTypes =
            {
                "Ship",
                "Truck",
                "Pipeline",
                "Train"
            };

            if (!validTransportTypes.Contains(shipment.TransportType))
            {
                throw new ArgumentException(
                    "Invalid transport type.");
            }

            if (string.IsNullOrWhiteSpace(shipment.Origin))
            {
                throw new ArgumentException("Origin is required.");
            }

            if (string.IsNullOrWhiteSpace(shipment.Destination))
            {
                throw new ArgumentException("Destination is required.");
            }

            if (shipment.Origin.Trim().Equals(
                shipment.Destination.Trim(),
                StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException(
                    "Origin and destination cannot be the same.");
            }

            if (shipment.ExpectedDeliveryDate.Date <
                shipment.DispatchDate.Date)
            {
                throw new ArgumentException(
                    "Expected delivery cannot be before dispatch.");
            }

            string[] validStatuses =
            {
                "Pending",
                "In Transit",
                "Delivered",
                "Delayed"
            };

            if (!validStatuses.Contains(shipment.DeliveryStatus))
            {
                throw new ArgumentException(
                    "Invalid shipment delivery status.");
            }
        }

        // SQL PARAMETERS
        private static void AddParameters(
            SqlCommand command,
            Shipment shipment)
        {
            command.Parameters.AddWithValue(
                "@ProcurementId",
                shipment.ProcurementId);

            command.Parameters.AddWithValue(
                "@TransportType",
                shipment.TransportType.Trim());

            command.Parameters.AddWithValue(
                "@Origin",
                shipment.Origin.Trim());

            command.Parameters.AddWithValue(
                "@Destination",
                shipment.Destination.Trim());

            command.Parameters.Add(
                "@DispatchDate",
                SqlDbType.Date).Value =
                shipment.DispatchDate.Date;

            command.Parameters.Add(
                "@ExpectedDeliveryDate",
                SqlDbType.Date).Value =
                shipment.ExpectedDeliveryDate.Date;

            command.Parameters.AddWithValue(
                "@DeliveryStatus",
                shipment.DeliveryStatus);
        }
    }
}
