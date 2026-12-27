
using Microsoft.Data.SqlClient;

namespace Petroflow.Data
{
    public class ReportsService
    {
        private readonly Database _database;

        public ReportsService(Database database)
        {
            _database = database;
        }

        public async Task<ReportsSnapshot> GetReportsAsync(
            DateTime startDate,
            DateTime endDate)
        {
            if (startDate.Date > endDate.Date)
            {
                throw new ArgumentException(
                    "Start date cannot be after end date.");
            }

            var result = new ReportsSnapshot();

            await using var connection = _database.GetConnection();
            await connection.OpenAsync();

            await LoadProcurementAsync(
                connection, result, startDate.Date, endDate.Date.AddDays(1));

            await LoadProductionAsync(
                connection, result, startDate.Date, endDate.Date.AddDays(1));

            await LoadShipmentsAsync(
                connection, result, startDate.Date, endDate.Date.AddDays(1));

            result.StartDate = startDate.Date;
            result.EndDate = endDate.Date;

            return result;
        }

        private static async Task LoadProcurementAsync(
            SqlConnection connection,
            ReportsSnapshot result,
            DateTime start,
            DateTime end)
        {
            const string query = @"
                SELECT
                    ProcurementId,
                    ISNULL(ProductName, 'Unknown') AS ProductName,
                    ISNULL(Quantity, 0) AS Quantity,
                    ISNULL(PricePerUnit, 0) AS PricePerUnit,
                    OrderDate,
                    ISNULL(Status, 'Unknown') AS Status
                FROM Procurement
                WHERE OrderDate >= @StartDate
                  AND OrderDate < @EndDate
                ORDER BY OrderDate DESC;";

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StartDate", start);
            command.Parameters.AddWithValue("@EndDate", end);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                var quantity = Convert.ToDecimal(reader["Quantity"]);
                var price = Convert.ToDecimal(reader["PricePerUnit"]);

                result.Procurement.Add(new ProcurementReportRow
                {
                    ProcurementId = Convert.ToInt32(reader["ProcurementId"]),
                    ProductName = reader["ProductName"].ToString() ?? "Unknown",
                    Quantity = quantity,
                    PricePerUnit = price,
                    TotalCost = quantity * price,
                    OrderDate = Convert.ToDateTime(reader["OrderDate"]),
                    Status = reader["Status"].ToString() ?? "Unknown"
                });
            }
        }

        private static async Task LoadProductionAsync(
            SqlConnection connection,
            ReportsSnapshot result,
            DateTime start,
            DateTime end)
        {
            const string query = @"
                SELECT
                    BatchId,
                    ISNULL(PetrolQuantity, 0) AS Petrol,
                    ISNULL(DieselQuantity, 0) AS Diesel,
                    ISNULL(JetFuelQuantity, 0) AS JetFuel,
                    ISNULL(LPGQuantity, 0) AS LPG,
                    ProductionDate
                FROM ProductionBatches
                WHERE ProductionDate >= @StartDate
                  AND ProductionDate < @EndDate
                ORDER BY ProductionDate DESC;";

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StartDate", start);
            command.Parameters.AddWithValue("@EndDate", end);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Production.Add(new ProductionReportRow
                {
                    BatchId = Convert.ToInt32(reader["BatchId"]),
                    Petrol = Convert.ToDecimal(reader["Petrol"]),
                    Diesel = Convert.ToDecimal(reader["Diesel"]),
                    JetFuel = Convert.ToDecimal(reader["JetFuel"]),
                    LPG = Convert.ToDecimal(reader["LPG"]),
                    ProductionDate = Convert.ToDateTime(reader["ProductionDate"])
                });
            }
        }

        private static async Task LoadShipmentsAsync(
            SqlConnection connection,
            ReportsSnapshot result,
            DateTime start,
            DateTime end)
        {
            const string query = @"
                SELECT
                    ShipmentId,
                    ISNULL(TransportType, 'Unknown') AS TransportType,
                    ISNULL(Origin, 'Unknown') AS Origin,
                    ISNULL(Destination, 'Unknown') AS Destination,
                    DispatchDate,
                    ExpectedDeliveryDate,
                    ISNULL(DeliveryStatus, 'Unknown') AS DeliveryStatus
                FROM Shipments
                WHERE DispatchDate >= @StartDate
                  AND DispatchDate < @EndDate
                ORDER BY DispatchDate DESC;";

            await using var command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@StartDate", start);
            command.Parameters.AddWithValue("@EndDate", end);

            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.Shipments.Add(new ShipmentReportRow
                {
                    ShipmentId = Convert.ToInt32(reader["ShipmentId"]),
                    TransportType = reader["TransportType"].ToString() ?? "Unknown",
                    Origin = reader["Origin"].ToString() ?? "Unknown",
                    Destination = reader["Destination"].ToString() ?? "Unknown",
                    DispatchDate = Convert.ToDateTime(reader["DispatchDate"]),
                    ExpectedDeliveryDate =
                        Convert.ToDateTime(reader["ExpectedDeliveryDate"]),
                    Status = reader["DeliveryStatus"].ToString() ?? "Unknown"
                });
            }
        }
    }

    public class ReportsSnapshot
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public List<ProcurementReportRow> Procurement { get; set; } = new();
        public List<ProductionReportRow> Production { get; set; } = new();
        public List<ShipmentReportRow> Shipments { get; set; } = new();

        public decimal TotalProcurementCost =>
            Procurement.Sum(x => x.TotalCost);

        public decimal TotalProcurementQuantity =>
            Procurement.Sum(x => x.Quantity);

        public decimal TotalProduced =>
            Production.Sum(x =>
                x.Petrol + x.Diesel + x.JetFuel + x.LPG);

        public int TotalShipments => Shipments.Count;
    }

    public class ProcurementReportRow
    {
        public int ProcurementId { get; set; }
        public string ProductName { get; set; } = "";
        public decimal Quantity { get; set; }
        public decimal PricePerUnit { get; set; }
        public decimal TotalCost { get; set; }
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "";
    }

    public class ProductionReportRow
    {
        public int BatchId { get; set; }
        public decimal Petrol { get; set; }
        public decimal Diesel { get; set; }
        public decimal JetFuel { get; set; }
        public decimal LPG { get; set; }
        public DateTime ProductionDate { get; set; }
    }

    public class ShipmentReportRow
    {
        public int ShipmentId { get; set; }
        public string TransportType { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime DispatchDate { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
        public string Status { get; set; } = "";
    }
}
