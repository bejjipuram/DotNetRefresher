using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Models
{
    public class Commuter
    {
        public int CardNumber { get; set; }

        public string CommuterName { get; set; }

        public string CommuterType { get; set; }

        public TravelSummary TravelSummary { get; set; }

        public Commuter()
        {
            TravelSummary = new TravelSummary();
        }
    }
}
