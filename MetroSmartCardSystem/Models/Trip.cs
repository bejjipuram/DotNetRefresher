using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Models
{
    public class Trip
    {
        public int EntryStationId { get; set; }

        public int ExitStationId { get; set; }

        public long EntryTime { get; set; }

        public long ExitTime { get; set; }

        public double Fare { get; set; }

        public string ZoneKey { get; set; }

        public string RouteName { get; set; }
    }
}
