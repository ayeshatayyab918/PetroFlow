
using Microsoft.Data.SqlClient;

namespace Petroflow.Data
{
    public class DashboardService
    {
        private readonly Database _database;

        public DashboardService(Database database)
        {
            _database = database;
        }

        public async Task<DashboardSnapshot> GetDashboardAsync()
        {
            var result = new DashboardSnapshot();

            await using var connection = _database.GetConnection();
            await connection.OpenAsync();

            result.TotalSuppliers = await GetIntAsync(
                connection,
                "SELECT COUNT(*) FROM Suppliers");

            result.TotalRefineries = await GetIntAsync(
                connection,
                "SELECT COUNT(*) FROM Refineries");

            result.TotalCustomers = await GetIntAsync(
                connection,
                "SELECT COUNT(*) FROM Customers");

            result.TotalShipments = await GetIntAsync(
                connection,
                "SELECT COUNT(*) FROM Shipments");

            result.TotalProcurement = await GetIntAsync(
                connection,
                "SELECT COUNT(*) FROM Procurement");

            result.ActiveShipments = await GetIntAsync(
                connection,
                @"SELECT COUNT(*)
                  FROM Shipments
                  WHERE ISNULL(DeliveryStatus, '') NOT IN
                  ('Delivered', 'Completed')");

            result.TotalInventory = await GetDecimalAsync(
                connection,
                "SELECT ISNULL(SUM(Quantity), 0) FROM Inventory");

            result.TotalProduction = await GetDecimalAsync(
                connection,
                @"SELECT ISNULL(SUM(
                    ISNULL(PetrolQuantity, 0) +
                    ISNULL(DieselQuantity, 0) +
                    ISNULL(JetFuelQuantity, 0) +
                    ISNULL(LPGQuantity, 0)
                  ), 0)
                  FROM ProductionBatches");

            await LoadProductionChart(connection, result);
            await LoadShipmentChart(connection, result);
            await LoadInventoryChart(connection, result);

            result.LastUpdated = DateTime.Now;

            return result;
        }

        private static async Task<int> GetIntAsync(
            SqlConnection connection,
            string query)
        {
            await using var command = new SqlCommand(query, connection);

            var value = await command.ExecuteScalarAsync();

            return Convert.ToInt32(value);
        }

        private static async Task<decimal> GetDecimalAsync(
            SqlConnection connection,
            string query)
        {
            await using var command = new SqlCommand(query, connection);

            var value = await command.ExecuteScalarAsync();

            return Convert.ToDecimal(value);
        }

        private static async Task LoadProductionChart(
            SqlConnection connection,
            DashboardSnapshot result)
        {
            const string query = @"
                SELECT
                    FORMAT(ProductionDate, 'MMM yyyy') AS MonthLabel,
                    SUM(ISNULL(PetrolQuantity, 0)) AS Petrol,
                    SUM(ISNULL(DieselQuantity, 0)) AS Diesel,
                    SUM(ISNULL(JetFuelQuantity, 0)) AS JetFuel,
                    SUM(ISNULL(LPGQuantity, 0)) AS LPG
                FROM ProductionBatches
                WHERE ProductionDate >= DATEADD(
                    MONTH, -5, CAST(GETDATE() AS date))
                GROUP BY YEAR(ProductionDate), MONTH(ProductionDate),
                         FORMAT(ProductionDate, 'MMM yyyy')
                ORDER BY YEAR(ProductionDate), MONTH(ProductionDate);";

            await using var command = new SqlCommand(query, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.ProductionLabels.Add(reader.GetString(0));
                result.PetrolSeries.Add(reader.GetDecimal(1));
                result.DieselSeries.Add(reader.GetDecimal(2));
                result.JetFuelSeries.Add(reader.GetDecimal(3));
                result.LPGSeries.Add(reader.GetDecimal(4));
            }
        }

        private static async Task LoadShipmentChart(
            SqlConnection connection,
            DashboardSnapshot result)
        {
            const string query = @"
                SELECT
                    ISNULL(DeliveryStatus, 'Unknown') AS StatusName,
                    COUNT(*) AS Total
                FROM Shipments
                GROUP BY ISNULL(DeliveryStatus, 'Unknown')
                ORDER BY Total DESC;";

            await using var command = new SqlCommand(query, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.ShipmentLabels.Add(reader.GetString(0));
                result.ShipmentValues.Add(reader.GetInt32(1));
            }
        }

        private static async Task LoadInventoryChart(
            SqlConnection connection,
            DashboardSnapshot result)
        {
            const string query = @"
                SELECT
                    ISNULL(ProductType, 'Other') AS Product,
                    SUM(ISNULL(Quantity, 0)) AS Total
                FROM Inventory
                GROUP BY ISNULL(ProductType, 'Other')
                ORDER BY Total DESC;";

            await using var command = new SqlCommand(query, connection);
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                result.InventoryLabels.Add(reader.GetString(0));
                result.InventoryValues.Add(reader.GetDecimal(1));
            }
        }
    }

    public class DashboardSnapshot
    {
        public int TotalSuppliers { get; set; }
        public int TotalRefineries { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalShipments { get; set; }
        public int TotalProcurement { get; set; }
        public int ActiveShipments { get; set; }

        public decimal TotalInventory { get; set; }
        public decimal TotalProduction { get; set; }

        public DateTime LastUpdated { get; set; }

        public List<string> ProductionLabels { get; set; } = new();
        public List<decimal> PetrolSeries { get; set; } = new();
        public List<decimal> DieselSeries { get; set; } = new();
        public List<decimal> JetFuelSeries { get; set; } = new();
        public List<decimal> LPGSeries { get; set; } = new();

        public List<string> ShipmentLabels { get; set; } = new();
        public List<int> ShipmentValues { get; set; } = new();

        public List<string> InventoryLabels { get; set; } = new();
        public List<decimal> InventoryValues { get; set; } = new();
    }
}
