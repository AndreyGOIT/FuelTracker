namespace FuelTracker.Api.Models
{
    public class FuelEntry
    {
        public int Id { get; set; }
        public int OdometerKm { get; set; }
        public decimal AmountEur { get; set; }
        public decimal Liters { get; set; }
        public DateTime DateUtc { get; set; }
    }
}
