using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Models
{
    public class Station
    {
        public int StationId { get; set; }

        public string StationName { get; set; }

        public int Zone { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}
