namespace Petroflow.Models
{
    public class Refinery
    {
        public int RefineryId { get; set; }

        public string RefineryName { get; set; } = "";

        public string Location { get; set; } = "";

        public decimal ProcessingCapacity { get; set; }
    }
}
