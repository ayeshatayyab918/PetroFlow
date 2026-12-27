
namespace Petroflow.Models
{
    public class Procurement
    {
        public int ProcurementId { get; set; }

        public int SupplierId { get; set; }

        public string SupplierName { get; set; } = "";

        public string ProductName { get; set; } = "Crude Oil";

        public decimal Quantity { get; set; }

        public decimal PricePerUnit { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Today;

        public string Status { get; set; } = "Pending";

        public decimal TotalCost
        {
            get { return Quantity * PricePerUnit; }
        }
    }
}
