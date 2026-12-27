using Microsoft.Data.SqlClient;
using System.Data;
using Petroflow.Models;

namespace Petroflow.Data
{
    public class ProductionBatchService
    {
        private readonly Database database;

        public ProductionBatchService(Database database)
        {
            this.database = database;
        }

        // GET ALL PRODUCTION BATCHES
        public async Task<List<ProductionBatch>> GetBatches()
        {
            List<ProductionBatch> batches = new();

            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                SELECT
                    b.BatchId,
                    b.RefineryId,
                    ISNULL(r.RefineryName, 'Unknown Refinery'),
                    ISNULL(b.CrudeOilQuantity, 0),
                    ISNULL(b.PetrolQuantity, 0),
                    ISNULL(b.DieselQuantity, 0),
                    ISNULL(b.JetFuelQuantity, 0),
                    ISNULL(b.LPGQuantity, 0),
                    ISNULL(b.ProductionDate, CAST(GETDATE() AS date))
                FROM ProductionBatches b
                LEFT JOIN Refineries r
                    ON b.RefineryId = r.RefineryId
                ORDER BY b.ProductionDate DESC, b.BatchId DESC";

            using SqlCommand command = new SqlCommand(query, connection);

            using SqlDataReader reader =
                await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                ProductionBatch batch = new ProductionBatch
                {
                    BatchId = reader.GetInt32(0),
                    RefineryId = reader.GetInt32(1),
                    RefineryName = reader.GetString(2),

                    CrudeOilQuantity = reader.GetDecimal(3),
                    PetrolQuantity = reader.GetDecimal(4),
                    DieselQuantity = reader.GetDecimal(5),
                    JetFuelQuantity = reader.GetDecimal(6),
                    LPGQuantity = reader.GetDecimal(7),

                    ProductionDate = reader.GetDateTime(8)
                };

                batches.Add(batch);
            }

            return batches;
        }

        // ADD NEW PRODUCTION BATCH
        public async Task AddBatch(ProductionBatch batch)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                INSERT INTO ProductionBatches
                (
                    RefineryId,
                    CrudeOilQuantity,
                    PetrolQuantity,
                    DieselQuantity,
                    JetFuelQuantity,
                    LPGQuantity,
                    ProductionDate
                )
                VALUES
                (
                    @RefineryId,
                    @CrudeOil,
                    @Petrol,
                    @Diesel,
                    @JetFuel,
                    @LPG,
                    @ProductionDate
                )";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, batch);

            await command.ExecuteNonQueryAsync();
        }

        // UPDATE PRODUCTION BATCH
        public async Task UpdateBatch(ProductionBatch batch)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                UPDATE ProductionBatches
                SET
                    RefineryId = @RefineryId,
                    CrudeOilQuantity = @CrudeOil,
                    PetrolQuantity = @Petrol,
                    DieselQuantity = @Diesel,
                    JetFuelQuantity = @JetFuel,
                    LPGQuantity = @LPG,
                    ProductionDate = @ProductionDate
                WHERE BatchId = @BatchId";

            using SqlCommand command = new SqlCommand(query, connection);

            AddParameters(command, batch);

            command.Parameters.Add("@BatchId", SqlDbType.Int).Value =
                batch.BatchId;

            await command.ExecuteNonQueryAsync();
        }

        // SQL PARAMETERS
        private static void AddParameters(
            SqlCommand command,
            ProductionBatch batch)
        {
            command.Parameters.Add("@RefineryId", SqlDbType.Int).Value =
                batch.RefineryId;

            AddDecimalParameter(command, "@CrudeOil",
                batch.CrudeOilQuantity);

            AddDecimalParameter(command, "@Petrol",
                batch.PetrolQuantity);

            AddDecimalParameter(command, "@Diesel",
                batch.DieselQuantity);

            AddDecimalParameter(command, "@JetFuel",
                batch.JetFuelQuantity);

            AddDecimalParameter(command, "@LPG",
                batch.LPGQuantity);

            command.Parameters.Add("@ProductionDate", SqlDbType.Date).Value =
                batch.ProductionDate.Date;
        }

        private static void AddDecimalParameter(
            SqlCommand command,
            string parameterName,
            decimal value)
        {
            SqlParameter parameter =
                command.Parameters.Add(parameterName, SqlDbType.Decimal);

            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = value;
        }

        // DELETE PRODUCTION BATCH
        public async Task DeleteBatch(int id)
        {
            using SqlConnection connection = database.GetConnection();
            await connection.OpenAsync();

            string query = @"
                DELETE FROM ProductionBatches
                WHERE BatchId = @BatchId";

            using SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.Add("@BatchId", SqlDbType.Int).Value = id;

            await command.ExecuteNonQueryAsync();
        }
    }
}