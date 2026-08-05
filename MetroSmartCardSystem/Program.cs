using MetroSmartCardSystem.Models;
using MetroSmartCardSystem.Services;
using System.Text.RegularExpressions;

namespace MetroSmartCardSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // First line
            string[] first =
                Console.ReadLine()!
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);

            int numberOfRequests = int.Parse(first[0]);
            double baseFare = double.Parse(first[1]);
            double perKmRate = double.Parse(first[2]);
            double maxDailyCap = double.Parse(first[3]);

            // Number of stations
            int stationCount = int.Parse(Console.ReadLine()!);

            List<Station> stations = new List<Station>();

            for (int i = 0; i < stationCount; i++)
            {
                string[] stationData =
                    Console.ReadLine()!
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries);

                Station station = new Station
                {
                    StationId = int.Parse(stationData[0]),
                    StationName = stationData[1],
                    Zone = int.Parse(stationData[2]),
                    Latitude = double.Parse(stationData[3]),
                    Longitude = double.Parse(stationData[4])
                };

                stations.Add(station);
            }

            MetroCardManager manager =
                new MetroCardManager(
                    stations,
                    baseFare,
                    perKmRate,
                    maxDailyCap);

            for (int i = 0; i < numberOfRequests; i++)
            {
                string input = Console.ReadLine()!;

                ExecuteCommand(manager, input);
            }
        }
        static void ExecuteCommand(
    MetroCardManager manager,
    string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return;

            string command = input.Split(' ')[0];

            switch (command)
            {
                case "issueCard":

                    Match match = Regex.Match(
    input,
    @"issueCard\s+(\d+)\s+""([^""]+)""\s+(\w+)");

                    int cardNumber =
                        int.Parse(match.Groups[1].Value);

                    string commuterName =
                        match.Groups[2].Value;

                    string commuterType =
                        match.Groups[3].Value;

                    manager.IssueCard(
                        cardNumber,
                        commuterName,
                        commuterType);

                    break;
                case "tapIn":

                    {
                        string[] data = input.Split(' ');

                        bool result = manager.TapIn(
                            int.Parse(data[1]),
                            int.Parse(data[2]),
                            long.Parse(data[3]));

                        Console.WriteLine(result);

                        break;
                    }
                case "tapOut":

                    {
                        string[] data = input.Split(' ');

                        bool result = manager.TapOut(
                            int.Parse(data[1]),
                            int.Parse(data[2]),
                            long.Parse(data[3]));

                        Console.WriteLine(result);

                        break;
                    }
                case "commuterInfo":

                    {
                        string[] data = input.Split(' ');

                        Commuter commuter =
                            manager.GetCommuterInfo(
                                int.Parse(data[1]));

                        if (commuter != null)
                        {
                            Console.WriteLine(
                                $"{commuter.CardNumber} " +
                                $"{commuter.CommuterName} " +
                                $"{commuter.CommuterType} " +
                                $"{commuter.TravelSummary.LastEntryStation} " +
                                $"{commuter.TravelSummary.LastExitStation} " +
                                $"{commuter.TravelSummary.LastEntryTime} " +
                                $"{commuter.TravelSummary.LastExitTime} " +
                                $"{commuter.TravelSummary.TotalFarePaid:F2} " +
                                $"{commuter.TravelSummary.TotalTrips} " +
                                $"{commuter.TravelSummary.AverageFarePerTrip:F2}");
                        }

                        break;
                    }
                case "fareHistory":

                    {
                        string[] data = input.Split(' ');

                        List<double> fares =
                            manager.FareHistory(
                                int.Parse(data[1]));

                        foreach (double fare in fares)
                        {
                            Console.WriteLine($"{fare:F2}");
                        }

                        break;
                    }
                case "zoneRevenue":

                    {
                        string[] data = input.Split(' ');

                        Dictionary<string, double> revenue =
                            manager.GetZoneWiseRevenue(
                                long.Parse(data[1]),
                                long.Parse(data[2]));

                        foreach (var item in revenue)
                        {
                            Console.WriteLine(
                                $"{item.Key}:{item.Value:F2}");
                        }

                        break;
                    }
                case "frequentRoute":

                    {
                        string[] data = input.Split(' ');

                        List<string> routes =
                            manager.GetFrequentRoute(
                                int.Parse(data[1]));

                        foreach (string route in routes)
                        {
                            Console.WriteLine(route);
                        }

                        break;
                    }
                case "dailySavings":

                    {
                        string[] data = input.Split(' ');

                        double savings =
                            manager.GetDailyPassSavings(
                                int.Parse(data[1]),
                                long.Parse(data[2]));

                        Console.WriteLine($"{savings:F2}");

                        break;
                    }
                default:
                    break;
            }
        }
    }
}