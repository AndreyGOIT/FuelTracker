using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FuelTracker.App.Models
{
    public class FuelEntryCreateModel
    {
        public int OdometerKm { get; set; }
        public decimal AmountEur { get; set; }
        public decimal Liters { get; set; }
        public DateTime DateUtc { get; set; }
    }
}
