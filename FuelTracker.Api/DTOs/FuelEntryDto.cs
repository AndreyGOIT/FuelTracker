namespace FuelTracker.Api.DTOs
{
    public class FuelEntryDto
    {
        public int Id { get; set; }
        public int OdometerKm { get; set; }
        public decimal AmountEur { get; set; }
        public decimal Liters { get; set; }
        public DateTime DateUtc { get; set; }
        public decimal? ConsumptionPerKm { get; set; }
    }

}
