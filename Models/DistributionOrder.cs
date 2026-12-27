namespace Petroflow.Models
{
    public class DistributionOrder
    {
        public int DistributionOrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string ProductName { get; set; } = "";
        public decimal Quantity { get; set; }
        public DateTime OrderDate { get; set; } = DateTime.Today;
        public DateTime DeliveryDate { get; set; } = DateTime.Today;
        public string Status { get; set; } = "Pending";
    }
}
