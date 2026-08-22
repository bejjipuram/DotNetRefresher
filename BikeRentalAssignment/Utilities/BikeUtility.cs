using BikeRentalAssignment.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BikeRentalAssignment.Utilities
{
    public class BikeUtility
    {
        public void AddBikeDetails(string model,
                                   string brand,
                                   int pricePerDay)
        {
            Bike bike = new Bike
            {
                Model = model,
                Brand = brand,
                PricePerDay = pricePerDay
            };

            int key = Program.bikeDetails.Count + 1;

            Program.bikeDetails.Add(key, bike);
        }

        public SortedDictionary<string, List<Bike>> GroupBikesByBrand()
        {
            SortedDictionary<string, List<Bike>> grouped =
                new SortedDictionary<string, List<Bike>>();

            foreach (var item in Program.bikeDetails)
            {
                Bike bike = item.Value;

                if (!grouped.ContainsKey(bike.Brand))
                {
                    grouped[bike.Brand] = new List<Bike>();
                }

                grouped[bike.Brand].Add(bike);
            }

            return grouped;
        }
    }
}
