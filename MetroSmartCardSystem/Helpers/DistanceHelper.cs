using MetroSmartCardSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Helpers
{
    public static class DistanceHelper
    {
        public static double CalculateDistance(Station s1, Station s2)
        {
            double lat1 = DegreesToRadians(s1.Latitude);
            double lon1 = DegreesToRadians(s1.Longitude);

            double lat2 = DegreesToRadians(s2.Latitude);
            double lon2 = DegreesToRadians(s2.Longitude);

            double dLat = lat2 - lat1;
            double dLon = lon2 - lon1;

            double a =
                Math.Pow(Math.Sin(dLat / 2), 2) +
                Math.Cos(lat1) *
                Math.Cos(lat2) *
                Math.Pow(Math.Sin(dLon / 2), 2);

            double c = 2 * Math.Asin(Math.Sqrt(a));

            const double earthRadius = 6371;

            return earthRadius * c;
        }

        private static double DegreesToRadians(double degree)
        {
            return degree * Math.PI / 180;
        }
    }
}
