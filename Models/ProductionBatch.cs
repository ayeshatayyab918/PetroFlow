namespace Petroflow.Models
{
    public class ProductionBatch
    {
        public int BatchId { get; set; }

        public int RefineryId { get; set; }

        public string RefineryName { get; set; } = "";

        public decimal CrudeOilQuantity { get; set; }

        public decimal PetrolQuantity { get; set; }

        public decimal DieselQuantity { get; set; }

        public decimal JetFuelQuantity { get; set; }

        public decimal LPGQuantity { get; set; }

        public DateTime ProductionDate { get; set; } = DateTime.Today;
    }
}