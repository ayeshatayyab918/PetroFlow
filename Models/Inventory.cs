namespace Petroflow.Models
{
    public class Inventory
    {
        public int InventoryId { get; set; }

        public string ProductName { get; set; } = "";

        public decimal Quantity { get; set; }

        public string ProductType { get; set; } = "";

        public DateTime LastUpdated { get; set; } = DateTime.Today;
    }
}
