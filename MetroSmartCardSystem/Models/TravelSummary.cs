using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Models
{
    public class TravelSummary
    {
        public long LastEntryStation { get; set; }

        public long LastExitStation { get; set; }

        public long LastEntryTime { get; set; }

        public long LastExitTime { get; set; }

        public double TotalFarePaid { get; set; }

        public int TotalTrips { get; set; }

        public double AverageFarePerTrip { get; set; }

        public TravelSummary()
        {
            LastEntryStation = -1;
            LastExitStation = -1;
            LastEntryTime = -1;
            LastExitTime = -1;
            TotalFarePaid = 0;
            TotalTrips = 0;
            AverageFarePerTrip = 0;
        }
    }
}
