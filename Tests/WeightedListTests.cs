using System;
using System.Collections.Generic;
using System.Linq;

// Unit tests for WeightedList class
public class WeightedListTests
{
    private WeightedList list;

    public WeightedListTests()
    {
        list = new WeightedList();
    }

    // ===== Graph Construction Tests =====
    [TestMethod]
    public void TestAddEdge_SingleEdge()
    {
        list.AddEdge("A", "B", 5);
        
        var results = list.ComputeAllShortestPaths();
        // Should be able to construct graph without errors
        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void TestAddEdge_MultipleEdges()
    {
        list.AddEdge("A", "B", 5);
        list.AddEdge("B", "C", 3);
        list.AddEdge("C", "D", 2);
        
        var results = list.ComputeAllShortestPaths();
        Assert.IsNotNull(results);
    }

    [TestMethod]
    public void TestAddExit_CreatesExit()
    {
        list.AddEdge("A", "B", 5);
        list.AddExit("B", "Exit1", 2);
        
        var exits = list.GetExitNodes();
        Assert.IsTrue(exits.Contains("Exit1"));
    }

    [TestMethod]
    public void TestAddSpecialNode_CreatesRoom()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        
        var rooms = list.GetRoomNodes();
        Assert.IsTrue(rooms.Contains("101"));
    }

    // ===== Room Detection Tests =====
    [TestMethod]
    public void TestGetRoomNodes_OnlyDigitRooms()
    {
        list.AddEdge("A", "B", 5);
        list.AddEdge("A", "101", 3);
        list.AddEdge("B", "202", 2);
        
        var rooms = list.GetRoomNodes();
        
        Assert.IsTrue(rooms.Contains("101"));
        Assert.IsTrue(rooms.Contains("202"));
        Assert.IsFalse(rooms.Contains("A"));
        Assert.IsFalse(rooms.Contains("B"));
    }

    [TestMethod]
    public void TestGetRoomNodes_Empty()
    {
        var rooms = list.GetRoomNodes();
        Assert.AreEqual(0, rooms.Count);
    }

    // ===== Exit Detection Tests =====
    [TestMethod]
    public void TestGetExitNodes_OnlyExitNodes()
    {
        list.AddEdge("A", "B", 5);
        list.AddExit("A", "Exit1", 2);
        list.AddExit("B", "Exit2", 3);
        
        var exits = list.GetExitNodes();
        
        Assert.IsTrue(exits.Contains("Exit1"));
        Assert.IsTrue(exits.Contains("Exit2"));
        Assert.IsFalse(exits.Contains("A"));
    }

    // ===== Dijkstra Tests =====
    [TestMethod]
    public void TestDijkstra_SimpleLinearPath()
    {
        // A -> B -> C -> Exit
        list.AddEdge("A", "B", 5);
        list.AddEdge("B", "C", 3);
        list.AddExit("C", "Exit1", 2);
        
        var (distance, path) = list.Dijkstra("A", new HashSet<string> { "Exit1" });
        
        Assert.AreEqual(10, distance); // 5 + 3 + 2
        Assert.IsTrue(path.Contains("A"));
        Assert.IsTrue(path.Contains("Exit1"));
    }

    [TestMethod]
    public void TestDijkstra_MultiplePathsChoosesShortest()
    {
        // A can reach Exit1 via two paths: A->B->Exit1 (10) or A->C->Exit1 (5)
        list.AddEdge("A", "B", 8);
        list.AddEdge("B", "Exit1", 2);
        list.AddEdge("A", "C", 3);
        list.AddExit("C", "Exit1", 2);
        
        var (distance, path) = list.Dijkstra("A", new HashSet<string> { "Exit1" });
        
        Assert.AreEqual(5, distance); // Should take A->C->Exit1 = 3 + 2
    }

    [TestMethod]
    public void TestDijkstra_NoPath()
    {
        list.AddEdge("A", "B", 5);
        list.AddExit("C", "Exit1", 2);
        
        var (distance, path) = list.Dijkstra("A", new HashSet<string> { "Exit1" });
        
        Assert.AreEqual(int.MaxValue, distance);
        Assert.AreEqual(0, path.Count);
    }

    [TestMethod]
    public void TestDijkstra_PathIncludesStartAndExit()
    {
        list.AddEdge("A", "B", 5);
        list.AddExit("B", "Exit1", 2);
        
        var (distance, path) = list.Dijkstra("A", new HashSet<string> { "Exit1" });
        
        Assert.IsTrue(path.First() == "A");
        Assert.IsTrue(path.Last() == "Exit1");
    }

    // ===== Shortest Paths Tests =====
    [TestMethod]
    public void TestComputeAllShortestPaths_IncludesAllRooms()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddSpecialNode("B", "102", 2);
        list.AddExit("B", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        
        Assert.IsTrue(results.ContainsKey("101"));
        Assert.IsTrue(results.ContainsKey("102"));
        Assert.IsFalse(results.ContainsKey("A")); // Not a room
    }

    [TestMethod]
    public void TestComputeAllShortestPaths_ValidDistances()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        
        Assert.AreEqual(10, results["101"].Distance); // 3 + 5 + 2
    }

    // ===== Choke Point Usage Tests =====
    [TestMethod]
    public void TestCountChokePointUsage_ExitUsage()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        var chokeUsers = list.CountChokePointUsage(results);
        
        Assert.IsTrue(chokeUsers.ContainsKey("Exit1"));
        Assert.AreEqual(30, chokeUsers["Exit1"]); // 30 students per room
    }

    [TestMethod]
    public void TestCountChokePointUsage_StairUsage()
    {
        list.AddEdge("A", "B", 5);
        list.AddEdge("B", "E", 3);
        list.AddSpecialNode("A", "101", 2);
        list.AddExit("E", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        var chokeUsers = list.CountChokePointUsage(results);
        
        // Path contains E, so CenterStair should be counted
        Assert.IsTrue(chokeUsers.ContainsKey("CenterStair"));
        Assert.AreEqual(30, chokeUsers["CenterStair"]);
    }

    [TestMethod]
    public void TestCountChokeUsageForGroups_EmptyGroups()
    {
        var groups = new List<EvacGroup>();
        var chokeUsers = list.CountChokeUsageForGroups(groups);
        
        Assert.AreEqual(0, chokeUsers.Count);
    }

    [TestMethod]
    public void TestCountChokeUsageForGroups_SingleGroup()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var paths = list.GetBestTwoPathsForRoom("101");
        var groups = new List<EvacGroup>
        {
            new EvacGroup { Room = "101", Students = 20, PathInfo = paths[0] }
        };
        
        var chokeUsers = list.CountChokeUsageForGroups(groups);
        
        Assert.IsTrue(chokeUsers.ContainsKey("Exit1"));
        Assert.AreEqual(20, chokeUsers["Exit1"]);
    }

    // ===== Choke Penalties Tests =====
    [TestMethod]
    public void TestComputeChokePenalties_NoOverload()
    {
        var chokeUsers = new Dictionary<string, int>
        {
            { "Exit1", 100 },
            { "CenterStair", 50 }
        };
        
        var penalties = list.ComputeChokePenalties(chokeUsers);
        
        Assert.AreEqual(0.0, penalties["Exit1"]);
        Assert.AreEqual(0.0, penalties["CenterStair"]);
    }

    [TestMethod]
    public void TestComputeChokePenalties_WithOverload()
    {
        var chokeUsers = new Dictionary<string, int>
        {
            { "Exit1", 400 }, // Capacity is 300, so 100 over
            { "CenterStair", 250 } // Capacity is 200, so 50 over
        };
        
        var penalties = list.ComputeChokePenalties(chokeUsers);
        
        // Exit1: (400 - 300) / 300 = 0.333...
        Assert.AreEqual((400 - 300) / 300.0, penalties["Exit1"], 0.001);
        // CenterStair: (250 - 200) / 200 = 0.25
        Assert.AreEqual((250 - 200) / 200.0, penalties["CenterStair"], 0.001);
    }

    [TestMethod]
    public void TestComputeChokePenalties_IgnoresUnknownChokes()
    {
        var chokeUsers = new Dictionary<string, int>
        {
            { "UnknownChoke", 500 }
        };
        
        var penalties = list.ComputeChokePenalties(chokeUsers);
        
        Assert.IsFalse(penalties.ContainsKey("UnknownChoke"));
    }

    // ===== Penalty Sum Tests =====
    [TestMethod]
    public void TestComputePenaltySumForPath_NoPenalties()
    {
        var path = new List<string> { "101", "A", "B", "Exit1" };
        var penalties = new Dictionary<string, double>();
        
        var penaltySum = list.ComputePenaltySumForPath(path, penalties);
        
        Assert.AreEqual(0.0, penaltySum);
    }

    [TestMethod]
    public void TestComputePenaltySumForPath_WithCenterStair()
    {
        var path = new List<string> { "101", "A", "E", "Exit1" };
        var penalties = new Dictionary<string, double>
        {
            { "CenterStair", 0.5 },
            { "Exit1", 0.1 }
        };
        
        var penaltySum = list.ComputePenaltySumForPath(path, penalties);
        
        // Should include CenterStair (0.5) and Exit1 (0.1)
        Assert.AreEqual(0.6, penaltySum, 0.001);
    }

    [TestMethod]
    public void TestComputePenaltySumForPath_WithLeftStair()
    {
        var path = new List<string> { "101", "A", "AA", "Exit1" };
        var penalties = new Dictionary<string, double>
        {
            { "SideStairLeft", 0.3 },
            { "Exit1", 0.1 }
        };
        
        var penaltySum = list.ComputePenaltySumForPath(path, penalties);
        
        Assert.AreEqual(0.4, penaltySum, 0.001);
    }

    [TestMethod]
    public void TestComputePenaltySumForPath_WithRightStair()
    {
        var path = new List<string> { "101", "A", "GG", "Exit1" };
        var penalties = new Dictionary<string, double>
        {
            { "SideStairRight", 0.2 },
            { "Exit1", 0.1 }
        };
        
        var penaltySum = list.ComputePenaltySumForPath(path, penalties);
        
        Assert.AreEqual(0.3, penaltySum, 0.001);
    }

    // ===== Best Two Paths Tests =====
    [TestMethod]
    public void TestGetBestTwoPathsForRoom_LessThanTwo()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var paths = list.GetBestTwoPathsForRoom("101");
        
        // Only one exit reachable
        Assert.AreEqual(1, paths.Count);
    }

    [TestMethod]
    public void TestGetBestTwoPathsForRoom_OrderedByShortest()
    {
        list.AddEdge("A", "B", 10);
        list.AddEdge("B", "C", 10);
        list.AddEdge("A", "D", 2);
        list.AddSpecialNode("A", "101", 1);
        list.AddExit("C", "Exit1", 1);
        list.AddExit("D", "Exit2", 1);
        
        var paths = list.GetBestTwoPathsForRoom("101");
        
        Assert.IsTrue(paths.Count >= 1);
        if (paths.Count >= 2)
        {
            Assert.IsTrue(paths[0].Distance <= paths[1].Distance);
        }
    }

    // ===== Optimization Tests =====
    [TestMethod]
    public void TestFindOptimalSplitFractions_ReturnsAllRooms()
    {
        // Build simple graph
        list.AddEdge("A", "B", 5);
        list.AddEdge("A", "C", 3);
        list.AddSpecialNode("A", "101", 2);
        list.AddExit("B", "Exit1", 2);
        list.AddExit("C", "Exit2", 2);
        
        var fractions = list.FindOptimalSplitFractions(30);
        
        Assert.IsTrue(fractions.ContainsKey("101"));
    }

    [TestMethod]
    public void TestFindOptimalSplitFractions_FractionsInValidRange()
    {
        list.AddEdge("A", "B", 5);
        list.AddEdge("A", "C", 3);
        list.AddSpecialNode("A", "101", 2);
        list.AddExit("B", "Exit1", 2);
        list.AddExit("C", "Exit2", 2);
        
        var fractions = list.FindOptimalSplitFractions(30);
        
        foreach (var kvp in fractions)
        {
            Assert.IsTrue(kvp.Value >= 0.0);
            Assert.IsTrue(kvp.Value <= 1.0);
        }
    }

    // ===== Adjusted Times Tests =====
    [TestMethod]
    public void TestComputeAdjustedTimes_NoOverload()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        var penalties = new Dictionary<string, double>(); // No penalties
        
        var adjusted = list.ComputeAdjustedTimes(results, penalties);
        
        // Without penalties, adjusted should equal base distance
        Assert.AreEqual(results["101"].Distance, adjusted["101"], 0.001);
    }

    [TestMethod]
    public void TestComputeAdjustedTimes_WithPenalties()
    {
        list.AddEdge("A", "E", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("E", "Exit1", 2);
        
        var results = list.ComputeAllShortestPaths();
        var penalties = new Dictionary<string, double>
        {
            { "CenterStair", 1.0 },
            { "Exit1", 0.5 }
        };
        
        var adjusted = list.ComputeAdjustedTimes(results, penalties);
        
        // With penalties, adjusted should be higher than base
        Assert.IsTrue(adjusted["101"] > results["101"].Distance);
    }

    // ===== Best Adjusted Paths Tests =====
    [TestMethod]
    public void TestComputeBestAdjustedPathsForAllRooms_IncludesAllRooms()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddSpecialNode("B", "102", 2);
        list.AddExit("B", "Exit1", 2);
        
        var penalties = new Dictionary<string, double>();
        var bestPaths = list.ComputeBestAdjustedPathsForAllRooms(penalties);
        
        Assert.IsTrue(bestPaths.ContainsKey("101"));
        Assert.IsTrue(bestPaths.ContainsKey("102"));
    }

    [TestMethod]
    public void TestComputeBestAdjustedPathForRoom_ReturnsValidTuple()
    {
        list.AddEdge("A", "B", 5);
        list.AddSpecialNode("A", "101", 3);
        list.AddExit("B", "Exit1", 2);
        
        var penalties = new Dictionary<string, double>();
        var (adjTime, baseDist, path, exit) = list.ComputeBestAdjustedPathForRoom("101", penalties);
        
        Assert.IsTrue(adjTime > 0);
        Assert.IsTrue(baseDist > 0);
        Assert.IsNotNull(path);
        Assert.IsNotNull(exit);
    }
}

// Simple test runner for console execution - COMMENTED OUT, use RunUnitTests.cs instead
/*
public class TestRunner
{
    public static void Main()
    {
        var testClass = new WeightedListTests();
        var testMethods = typeof(WeightedListTests)
            .GetMethods()
            .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0)
            .ToList();

        int passed = 0;
        int failed = 0;

        Console.WriteLine($"Running {testMethods.Count} tests...\n");

        foreach (var method in testMethods)
        {
            try
            {
                method.Invoke(testClass, null);
                Console.WriteLine($"✓ {method.Name}");
                passed++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ {method.Name}");
                if (ex.InnerException != null)
                    Console.WriteLine($"  Error: {ex.InnerException.Message}");
                else
                    Console.WriteLine($"  Error: {ex.Message}");
                failed++;
            }
        }

        Console.WriteLine($"\n\nResults: {passed} passed, {failed} failed");
        Environment.Exit(failed > 0 ? 1 : 0);
    }
}
*/

// Test attribute for marking test methods
[AttributeUsage(AttributeTargets.Method)]
public class TestMethodAttribute : Attribute { }

// Assert helper class
public static class Assert
{
    public static void IsTrue(bool condition, string message = "Expected true")
    {
        if (!condition)
            throw new AssertionException(message);
    }

    public static void IsFalse(bool condition, string message = "Expected false")
    {
        if (condition)
            throw new AssertionException(message);
    }

    public static void AreEqual(object expected, object actual, double tolerance = 0.0, string message = "")
    {
        // Support numeric comparisons (int vs double) using tolerance
        try
        {
            var expConv = expected as IConvertible;
            var actConv = actual as IConvertible;

            if (expConv != null && actConv != null)
            {
                // Try numeric comparison
                double ed = Convert.ToDouble(expected);
                double ad = Convert.ToDouble(actual);
                if (Math.Abs(ed - ad) > tolerance)
                    throw new AssertionException(message != "" ? message : $"Expected {expected}, got {actual}");
                return;
            }
        }
        catch
        {
            // Fall back to object equality below
        }

        if (!Equals(expected, actual))
        {
            throw new AssertionException(message != "" ? message : $"Expected {expected}, got {actual}");
        }
    }

    public static void IsNotNull(object obj, string message = "Expected non-null")
    {
        if (obj == null)
            throw new AssertionException(message);
    }

    public static void AreEqual(int expected, int actual, string message = "")
    {
        if (expected != actual)
            throw new AssertionException(message != "" ? message : $"Expected {expected}, got {actual}");
    }
}

public class AssertionException : Exception
{
    public AssertionException(string message) : base(message) { }
}
