namespace Petroflow.Models
{
    public class Shipment
    {
        public int ShipmentId { get; set; }
        public int ProcurementId { get; set; }
        public string ProcurementName { get; set; } = "";
        public string TransportType { get; set; } = "";
        public string Origin { get; set; } = "";
        public string Destination { get; set; } = "";
        public DateTime DispatchDate { get; set; } = DateTime.Today;
        public DateTime ExpectedDeliveryDate { get; set; } = DateTime.Today;
        public string DeliveryStatus { get; set; } = "Pending";
    }
}