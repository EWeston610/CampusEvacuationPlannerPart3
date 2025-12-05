using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length > 0 && args[0].Equals("run-tests", StringComparison.OrdinalIgnoreCase))
        {
            // Run the lightweight unit test runner included in Tests/RunUnitTests.cs
            RunUnitTests.RunAllTests();
            return;
        }

        WeightedList list = new WeightedList();
        BuildingData.LoadGraph(list);

        //Part 1 
        DisplayQuickestExits(list);

        //Part 2
        var results = list.ComputeAllShortestPaths();
        var chokeUsers = list.CountChokePointUsage(results);
        var penalties = list.ComputeChokePenalties(chokeUsers);
        var adjusted = list.ComputeAdjustedTimes(results, penalties);
        var bestPaths = list.ComputeBestAdjustedPathsForAllRooms(penalties);

        DisplayChokeUsage(chokeUsers);
        DisplayPenalties(penalties);
        DisplayOverloadedChokes(chokeUsers, penalties);
        DisplayAdjustedTimes(results, adjusted, penalties);
        DisplayBestAdjustedRoutes(bestPaths);
    }

    static void DisplayQuickestExits(WeightedList list)
    {
        list.FindAndDisplayQuickestExits();
    }
    static void DisplayChokeUsage(Dictionary<string, int> chokeUsers)
    {
        Console.WriteLine("\nChoke Usage:");
        foreach (var kv in chokeUsers)
            Console.WriteLine($"{kv.Key}: {kv.Value}");
    }
    static void DisplayPenalties(Dictionary<string, double> penalties)
    {
        Console.WriteLine("\nPenalties:");
        foreach (var kv in penalties)
            Console.WriteLine($"{kv.Key}: {kv.Value}");
    }
    static void DisplayOverloadedChokes(Dictionary<string, int> chokeUsers,
                                        Dictionary<string, double> penalties)
    {
        Console.WriteLine("\nOverloaded choke points:");

        var capacity = new Dictionary<string, int>
    {
        { "CenterStair", 200 },
        { "SideStairLeft", 100 },
        { "SideStairRight", 100 },
        { "Exit1", 300 },
        { "Exit2", 300 },
        { "Exit3", 300 },
        { "Exit4", 300 },
        { "Exit5", 300 }
    };

        foreach (var kv in chokeUsers)
        {
            string choke = kv.Key;
            int users = kv.Value;

            if (!capacity.TryGetValue(choke, out int cap))
                continue;

            if (users > cap)
            {
                double pen = penalties.GetValueOrDefault(choke, 0);
                Console.WriteLine(
                    $"{choke}: users = {users}, capacity = {cap}, OVERLOADED by {users - cap}, penalty = {pen:F2}"
                );
            }
        }
    }
    static void DisplayAdjustedTimes(
        Dictionary<string, RoomResult> results,
        Dictionary<string, double> adjusted,
        Dictionary<string, double> penalties)
    {
        Console.WriteLine("\nAdjusted evacuation times:");

        foreach (var kv in results)
        {
            string room = kv.Key;
            var res = kv.Value;

            double penaltySum = penalties.GetValueOrDefault(res.Exit, 0);
            penaltySum += res.Path.Contains("E") || res.Path.Contains("DD") || res.Path.Contains("CCC") ? penalties.GetValueOrDefault("CenterStair", 0) : 0;
            penaltySum += res.Path.Contains("A") || res.Path.Contains("AA") || res.Path.Contains("AAA") ? penalties.GetValueOrDefault("SideStairLeft", 0) : 0;
            penaltySum += res.Path.Contains("GG") || res.Path.Contains("GGG") ? penalties.GetValueOrDefault("SideStairRight", 0) : 0;

            Console.WriteLine(
                $"Room {room}: base = {res.Distance}, exit = {res.Exit}, penaltySum = {penaltySum:F2}, adjusted = {adjusted[room]:F2}, path = ({string.Join(" to ", res.Path)})"
            );
        }
    }
    static void DisplayBestAdjustedRoutes(
        Dictionary<string, (double adjusted, int baseDist, List<string> path, string exit)> bestPaths)
    {
        Console.WriteLine("\nBest Adjusted Routes:");
        foreach (var kv in bestPaths)
        {
            string room = kv.Key;
            var (bestAdj, baseDist, path, exit) = kv.Value;

            Console.WriteLine(
                $"Room {room}: bestExit = {exit}, base = {baseDist}, adjusted = {bestAdj:F2}, path = ({string.Join(" to ", path)})"
            );
        }
    }




}