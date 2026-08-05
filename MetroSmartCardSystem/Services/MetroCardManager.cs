using MetroSmartCardSystem.Helpers;
using MetroSmartCardSystem.Interfaces;
using MetroSmartCardSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetroSmartCardSystem.Services
{
    public class MetroCardManager : IMetroOperations
    {
        // Card Number -> Commuter
        private readonly Dictionary<int, Commuter> commuters;

        // StationId -> Station
        private readonly Dictionary<int, Station> stations;

        // Card Number -> Active Journey
        private readonly Dictionary<int, Journey> activeJourneys;

        // Card Number -> Fare History
        private readonly Dictionary<int, List<double>> fareHistories;

        // Card Number -> Route Frequency
        private readonly Dictionary<int, Dictionary<string, int>> routeCounts;

        // Card Number -> Trips
        private readonly Dictionary<int, List<Trip>> tripHistories;

        // Card Number -> (Day -> Amount Paid)
        private readonly Dictionary<int, Dictionary<long, double>> dailyFareMap;

        private readonly double baseFare;
        private readonly double perKmRate;
        private readonly double maxDailyCap;

        public MetroCardManager(
            List<Station> stationList,
            double baseFare,
            double perKmRate,
            double maxDailyCap)
        {
            commuters = new Dictionary<int, Commuter>();

            stations = new Dictionary<int, Station>();

            activeJourneys = new Dictionary<int, Journey>();

            fareHistories = new Dictionary<int, List<double>>();

            routeCounts = new Dictionary<int, Dictionary<string, int>>();

            tripHistories = new Dictionary<int, List<Trip>>();

            dailyFareMap = new Dictionary<int, Dictionary<long, double>>();

            foreach (Station station in stationList)
            {
                stations.Add(station.StationId, station);
            }

            this.baseFare = baseFare;
            this.perKmRate = perKmRate;
            this.maxDailyCap = maxDailyCap;
        }
        public void IssueCard(int cardNumber,
                      string commuterName,
                      string commuterType)
        {
            if (commuters.ContainsKey(cardNumber))
                return;

            Commuter commuter = new Commuter
            {
                CardNumber = cardNumber,
                CommuterName = commuterName,
                CommuterType = commuterType,
                TravelSummary = new TravelSummary()
            };

            commuters.Add(cardNumber, commuter);

            fareHistories.Add(cardNumber, new List<double>());

            routeCounts.Add(cardNumber, new Dictionary<string, int>());

            tripHistories.Add(cardNumber, new List<Trip>());

            dailyFareMap.Add(cardNumber,
                new Dictionary<long, double>());
        }
        public bool TapIn(int cardNumber,
                  int stationId,
                  long epochTime)
        {
            if (!commuters.ContainsKey(cardNumber))
                return false;

            if (!stations.ContainsKey(stationId))
                return false;

            if (activeJourneys.ContainsKey(cardNumber))
                return false;

            activeJourneys.Add(cardNumber,
                new Journey(stationId, epochTime));

            commuters[cardNumber]
                .TravelSummary
                .LastEntryStation = stationId;

            commuters[cardNumber]
                .TravelSummary
                .LastEntryTime = epochTime;

            return true;
        }
        private double GetDiscountMultiplier(string commuterType)
        {
            return commuterType switch
            {
                "SENIOR" => 0.50,
                "STUDENT" => 0.75,
                "CHILD" => 0.25,
                _ => 1.00
            };
        }
        public bool TapOut(int cardNumber,
                   int stationId,
                   long epochTime)
        {
            // Card must exist
            if (!commuters.ContainsKey(cardNumber))
                return false;

            // Station must exist
            if (!stations.ContainsKey(stationId))
                return false;

            // User must have tapped in
            if (!activeJourneys.ContainsKey(cardNumber))
                return false;

            Journey journey = activeJourneys[cardNumber];

            // Exit time must be after entry time
            if (epochTime <= journey.EntryTime)
                return false;

            // Entry and exit stations cannot be the same
            if (journey.EntryStationId == stationId)
                return false;

            Station entryStation = stations[journey.EntryStationId];
            Station exitStation = stations[stationId];

            double distance =
                DistanceHelper.CalculateDistance(entryStation, exitStation);

            double duration =
                (epochTime - journey.EntryTime) / (1000.0 * 60);

            double fare;

            if (duration > 120)
            {
                fare = baseFare * 3;
            }
            else
            {
                fare = baseFare + (distance * perKmRate);
            }

            // Apply commuter discount
            fare *= GetDiscountMultiplier(commuters[cardNumber].CommuterType);

            // Determine the travel day (based on entry time)
            long day = journey.EntryTime / 86400000L;

            double todaySpent = 0;

            if (dailyFareMap[cardNumber].ContainsKey(day))
            {
                todaySpent = dailyFareMap[cardNumber][day];
            }

            // Apply daily cap
            if (todaySpent >= maxDailyCap)
            {
                fare = 0;
            }
            else if (todaySpent + fare > maxDailyCap)
            {
                fare = maxDailyCap - todaySpent;
            }

            dailyFareMap[cardNumber][day] = todaySpent + fare;

            // Update travel summary
            TravelSummary summary = commuters[cardNumber].TravelSummary;

            summary.LastExitStation = stationId;
            summary.LastExitTime = epochTime;
            summary.TotalFarePaid += fare;
            summary.TotalTrips++;

            summary.AverageFarePerTrip =
                summary.TotalFarePaid / summary.TotalTrips;

            // Save fare history
            fareHistories[cardNumber].Add(fare);

            // Save route frequency
            string route =
                $"{entryStation.StationName} to {exitStation.StationName}";

            if (!routeCounts[cardNumber].ContainsKey(route))
            {
                routeCounts[cardNumber][route] = 0;
            }

            routeCounts[cardNumber][route]++;

            // Save trip history
            Trip trip = new Trip
            {
                EntryStationId = entryStation.StationId,
                ExitStationId = exitStation.StationId,
                EntryTime = journey.EntryTime,
                ExitTime = epochTime,
                Fare = fare,
                ZoneKey = $"Zone{entryStation.Zone}-Zone{exitStation.Zone}",
                RouteName = route
            };

            tripHistories[cardNumber].Add(trip);

            // End active journey
            activeJourneys.Remove(cardNumber);

            return true;
        }
        public Commuter GetCommuterInfo(int cardNumber)
        {
            if (!commuters.ContainsKey(cardNumber))
                return null;

            return commuters[cardNumber];
        }
        public List<double> FareHistory(int cardNumber)
        {
            if (!fareHistories.ContainsKey(cardNumber))
                return new List<double>();

            return fareHistories[cardNumber]
                    .OrderByDescending(f => f)
                    .Take(5)
                    .ToList();
        }
        public Dictionary<string, double> GetZoneWiseRevenue(long startTime,
                                                     long endTime)
        {
            Dictionary<string, double> revenue =
                new Dictionary<string, double>();

            foreach (var commuterTrips in tripHistories.Values)
            {
                foreach (var trip in commuterTrips)
                {
                    if (trip.EntryTime >= startTime &&
                        trip.ExitTime <= endTime)
                    {
                        if (!revenue.ContainsKey(trip.ZoneKey))
                        {
                            revenue[trip.ZoneKey] = 0;
                        }

                        revenue[trip.ZoneKey] += trip.Fare;
                    }
                }
            }

            return revenue
                .OrderByDescending(x => x.Value)
                .ToDictionary(x => x.Key,
                              x => x.Value);
        }
        public List<string> GetFrequentRoute(int cardNumber)
        {
            if (!routeCounts.ContainsKey(cardNumber))
                return new List<string>();

            return routeCounts[cardNumber]
                    .OrderByDescending(x => x.Value)
                    .Take(3)
                    .Select(x => x.Key)
                    .ToList();
        }
        public double GetDailyPassSavings(int cardNumber,
                                  long date)
        {
            if (!dailyFareMap.ContainsKey(cardNumber))
                return 0;

            if (!dailyFareMap[cardNumber].ContainsKey(date))
                return 0;

            double actualFare = dailyFareMap[cardNumber][date];

            double dailyPassCost = maxDailyCap * 0.8;

            double savings = actualFare - dailyPassCost;

            if (savings < 0)
                return 0;

            return savings;
        }
    }
}
