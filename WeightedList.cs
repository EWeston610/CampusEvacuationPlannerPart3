using System;
using System.Collections.Generic;
using System.Linq;

public class RoomResult
{
    public int Distance { get; set; }
    public List<string> Path { get; set; } = new List<string>();
    public string Exit { get; set; } = string.Empty;
}

// Helper record used by tests and grouping logic
public class PathInfo
{
    public int Distance { get; set; }
    public List<string> Path { get; set; } = new List<string>();
    public string Exit { get; set; } = string.Empty;
}

public class EvacGroup
{
    public string Room { get; set; } = string.Empty;
    public int Students { get; set; }
    public PathInfo PathInfo { get; set; } = new PathInfo();
}

class WeightedList
{
    public static readonly Dictionary<string, int> Capacity = new()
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

    //Store Graph
    Dictionary<string, List<(string neighbor, int weight)>> graph = new();

    //Make Graph
    public void AddEdge(string from, string to, int weight)
    {
        graph.TryAdd(from, new());
        graph.TryAdd(to, new());

        graph[from].Add((to, weight));
        graph[to].Add((from, weight));
    }

    public void AddExit(string hallwayNode, string exitName, int weight)
    {
        AddEdge(hallwayNode, exitName, weight);
    }

    public void AddSpecialNode(string hallwayNode, string roomName, int weight)
    {
        AddEdge(hallwayNode, roomName, weight);
    }

    public HashSet<string> GetExitNodes()
    {
        return new HashSet<string>(
            graph.Keys.Where(n => n.StartsWith("Exit"))
        );
    }

    public List<string> GetRoomNodes()
    {
        return graph.Keys
            .Where(key => key.All(char.IsDigit))
            .ToList();
    }

    //Finding Routes
    public void FindAndDisplayQuickestExits()
    {
        var rooms = GetRoomNodes();
        var exits = GetExitNodes();

        foreach (var room in rooms)
        {
            var (distance, path) = Dijkstra(room, exits);
            Console.WriteLine($"Room {room}: distance = {distance}, path = ({string.Join(" to ", path)})");
        }
    }

    public (int distance, List<string> path) Dijkstra(string start, HashSet<string> exits)
    {
        var dist = graph.Keys.ToDictionary(node => node, _ => int.MaxValue);
        dist[start] = 0;

        var pq = new PriorityQueue<string, int>();
        pq.Enqueue(start, 0);

        //tracks which nodes have been popped from the queue
        var visited = new HashSet<string>();
        //remembers parents for reconstructing the final path
        var prev = new Dictionary<string, string>();

        string reachedExit = null;

        while (pq.Count > 0)
        {
            string current = pq.Dequeue();

            //Skip if node is finished 
            if (!visited.Add(current))
                continue;

            if (exits.Contains(current)) //Stop if there's an exit
            {
                reachedExit = current;
                break;
            }

            // If newDist beats previous best dist, update and set in the queue
            foreach (var (neighbor, weight) in graph[current])
            {
                int newDist = dist[current] + weight;

                if (newDist < dist[neighbor])
                {
                    dist[neighbor] = newDist;
                    prev[neighbor] = current;
                    pq.Enqueue(neighbor, newDist);
                }
            }
        }

        if (reachedExit == null) //Something is broken
            return (int.MaxValue, new List<string>());

        //Reconstruct pathway
        var path = new List<string>();
        string node = reachedExit;

        while (node != start)
        {
            path.Add(node);
            node = prev[node];
        }

        path.Add(start);
        path.Reverse();

        return (dist[reachedExit], path);
    }

    //Count choke and penalties

    public Dictionary<string, int> CountChokePointUsage(Dictionary<string, RoomResult> results)
    {
        var chokeUsers = new Dictionary<string, int>();
        const int StudentsPerRoom = 30;

        void Add(string choke, int amt)
        {
            chokeUsers.TryAdd(choke, 0);
            chokeUsers[choke] += amt;
        }

        foreach (var kvp in results)
        {
            var path = kvp.Value.Path;
            string exitNode = kvp.Value.Exit;

            Add(exitNode, StudentsPerRoom);

            if (path.Contains("E") || path.Contains("DD") || path.Contains("CCC"))
                Add("CenterStair", StudentsPerRoom);

            if (path.Contains("A") || path.Contains("AA") || path.Contains("AAA"))
                Add("SideStairLeft", StudentsPerRoom);

            if (path.Contains("GG") || path.Contains("GGG"))
                Add("SideStairRight", StudentsPerRoom);
        }

        return chokeUsers;
    }

    public Dictionary<string, double> ComputeChokePenalties(Dictionary<string, int> chokeUsers)
    {
        var penalties = new Dictionary<string, double>();

        foreach (var kvp in chokeUsers)
        {
            if (!Capacity.TryGetValue(kvp.Key, out int cap))
                continue;

            int users = kvp.Value;
            penalties[kvp.Key] = users <= cap ? 0 : (users - cap) / (double)cap;
        }

        return penalties;
    }

    //Find Times

    public double ComputePenaltySumForPath(List<string> path, Dictionary<string, double> penalties)
    {
        double sum = 0;

        if (path.Contains("E") || path.Contains("DD") || path.Contains("CCC"))
            sum += penalties.GetValueOrDefault("CenterStair", 0);

        if (path.Contains("A") || path.Contains("AA") || path.Contains("AAA"))
            sum += penalties.GetValueOrDefault("SideStairLeft", 0);

        if (path.Contains("GG") || path.Contains("GGG"))
            sum += penalties.GetValueOrDefault("SideStairRight", 0);

        sum += penalties.GetValueOrDefault(path.Last(), 0);

        return sum;
    }

    public Dictionary<string, double> ComputeAdjustedTimes(
        Dictionary<string, RoomResult> results,
        Dictionary<string, double> penalties)
    {
        var adjusted = new Dictionary<string, double>();

        foreach (var kvp in results)
        {
            var res = kvp.Value;
            double penaltySum = ComputePenaltySumForPath(res.Path, penalties);
            adjusted[kvp.Key] = res.Distance * (1 + penaltySum);
        }

        return adjusted;
    }


    //Finding Routes

    public Dictionary<string, RoomResult> ComputeAllShortestPaths()
    {
        var rooms = GetRoomNodes();
        var exits = GetExitNodes();

        var results = new Dictionary<string, RoomResult>();

        foreach (var room in rooms)
        {
            var (distance, path) = Dijkstra(room, exits);
            results[room] = new RoomResult
            {
                Distance = distance,
                Path = path,
                Exit = path.Last()
            };
        }

        return results;
    }

    public (double adjustedTime, int baseDistance, List<string> path, string exit)
        ComputeBestAdjustedPathForRoom(string room, Dictionary<string, double> penalties)
    {
        var exits = GetExitNodes();
        double best = double.PositiveInfinity;
        int bestDist = int.MaxValue;
        List<string> bestPath = new List<string>();
        string bestExit = "UNKNOWN";

        foreach (var exit in exits)
        {
            var (dist, path) = Dijkstra(room, new HashSet<string> { exit });
            if (dist == int.MaxValue) continue;

            double penaltySum = ComputePenaltySumForPath(path, penalties);
            double adjusted = dist * (1 + penaltySum);

            if (adjusted < best)
            {
                best = adjusted;
                bestDist = dist;
                bestPath = path;
                bestExit = exit;
            }
        }

        return (best, bestDist, bestPath, bestExit);
    }

    // Return up to two best path options for a room, ordered by distance
    public List<PathInfo> GetBestTwoPathsForRoom(string room)
    {
        var exits = GetExitNodes();
        var list = new List<PathInfo>();

        foreach (var exit in exits)
        {
            var (dist, path) = Dijkstra(room, new HashSet<string> { exit });
            if (dist == int.MaxValue) continue;

            list.Add(new PathInfo { Distance = dist, Path = path, Exit = exit });
        }

        list.Sort((a, b) => a.Distance.CompareTo(b.Distance));

        if (list.Count > 2)
            return list.Take(2).ToList();

        return list;
    }

    // Count choke usage from EvacGroup assignments
    public Dictionary<string, int> CountChokeUsageForGroups(List<EvacGroup> groups)
    {
        var chokeUsers = new Dictionary<string, int>();

        void Add(string choke, int amt)
        {
            chokeUsers.TryAdd(choke, 0);
            chokeUsers[choke] += amt;
        }

        foreach (var g in groups)
        {
            if (g == null) continue;
            var path = g.PathInfo?.Path ?? new List<string>();
            var exitNode = g.PathInfo?.Exit ?? string.Empty;

            if (!string.IsNullOrEmpty(exitNode))
                Add(exitNode, g.Students);

            if (path.Contains("E") || path.Contains("DD") || path.Contains("CCC"))
                Add("CenterStair", g.Students);

            if (path.Contains("A") || path.Contains("AA") || path.Contains("AAA"))
                Add("SideStairLeft", g.Students);

            if (path.Contains("GG") || path.Contains("GGG"))
                Add("SideStairRight", g.Students);
        }

        return chokeUsers;
    }

    // Simple stub optimizer used by tests: returns 0.0 for all rooms (no split)
    public Dictionary<string, double> FindOptimalSplitFractions(int studentsPerRoom)
    {
        var rooms = GetRoomNodes();
        var dict = new Dictionary<string, double>();

        foreach (var r in rooms)
            dict[r] = 0.0; // default: all students to primary path

        return dict;
    }

    public Dictionary<string, (double adjusted, int baseDist, List<string> path, string exit)>
        ComputeBestAdjustedPathsForAllRooms(Dictionary<string, double> penalties)
    {
        var rooms = GetRoomNodes();
        var result = new Dictionary<string, (double, int, List<string>, string)>();

        foreach (var room in rooms)
        {
            result[room] = ComputeBestAdjustedPathForRoom(room, penalties);
        }

        return result;
    }
}
