using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Models
{
    public class Journey
    {
        public int EntryStationId { get; set; }

        public long EntryTime { get; set; }

        public Journey(int stationId, long entryTime)
        {
            EntryStationId = stationId;
            EntryTime = entryTime;
        }
    }
}
