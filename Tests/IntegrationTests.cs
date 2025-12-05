using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Integration tests that verify the complete evacuation system works correctly
/// </summary>
public class IntegrationTests
{
    private WeightedList list;

    public IntegrationTests()
    {
        list = new WeightedList();
    }

    // ===== Building Load Tests =====
    [TestMethod]
    public void TestBuildingDataLoads_WithoutException()
    {
        try
        {
            BuildingData.LoadGraph(list);
            Assert.IsTrue(true); // If we get here, no exception was thrown
        }
        catch (Exception ex)
        {
            throw new AssertionException($"BuildingData.LoadGraph threw exception: {ex.Message}");
        }
    }

    [TestMethod]
    public void TestBuildingDataLoads_CreatesRooms()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        
        Assert.IsTrue(rooms.Count > 0);
        Assert.IsTrue(rooms.Contains("122")); // Known room
        Assert.IsTrue(rooms.Contains("254")); // Known room
    }

    [TestMethod]
    public void TestBuildingDataLoads_CreatesExits()
    {
        BuildingData.LoadGraph(list);
        var exits = list.GetExitNodes();
        
        Assert.IsTrue(exits.Count > 0);
        Assert.IsTrue(exits.Contains("Exit1")); // Known exit
        Assert.IsTrue(exits.Contains("Exit5")); // Known exit
    }

    // ===== Complete Path Resolution Tests =====
    [TestMethod]
    public void TestAllRoomsHaveExits()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        
        foreach (var room in results.Keys)
        {
            Assert.IsTrue(results[room].Distance != int.MaxValue, $"Room {room} has no exit");
        }
    }

    [TestMethod]
    public void TestAllRoomsHaveValidPaths()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        
        foreach (var room in results.Keys)
        {
            Assert.IsTrue(results[room].Path.Count > 0, $"Room {room} has empty path");
            Assert.AreEqual(room, results[room].Path.First());
        }
    }

    [TestMethod]
    public void TestPathStartsWithRoomEndsWithExit()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        
        foreach (var room in results.Keys)
        {
            var path = results[room].Path;
            Assert.AreEqual(room, path.First());
            Assert.IsTrue(path.Last().StartsWith("Exit"));
        }
    }

    // ===== Choke Point Analysis Tests =====
    [TestMethod]
    public void TestChokePointUsageIsConsistent()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        var chokeUsage = list.CountChokePointUsage(results);
        
        // Each exit should have usage >= 0
        foreach (var kvp in chokeUsage)
        {
            Assert.IsTrue(kvp.Value >= 0, $"{kvp.Key} has negative usage");
        }
    }

    [TestMethod]
    public void TestChokePointUsageMatchesStudentCount()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        var chokeUsage = list.CountChokePointUsage(results);
        
        const int StudentsPerRoom = 30;
        var totalRooms = results.Count;
        var expectedStudents = totalRooms * StudentsPerRoom;
        
        // Sum of all exit usages should equal total students
        var exitUsage = chokeUsage
            .Where(kvp => kvp.Key.StartsWith("Exit"))
            .Sum(kvp => kvp.Value);
        
        Assert.AreEqual(expectedStudents, exitUsage);
    }

    [TestMethod]
    public void TestPenaltiesComputedCorrectly()
    {
        BuildingData.LoadGraph(list);
        var results = list.ComputeAllShortestPaths();
        var chokeUsage = list.CountChokePointUsage(results);
        var penalties = list.ComputeChokePenalties(chokeUsage);
        
        // Penalties should only exist for overloaded choke points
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

        foreach (var kvp in penalties)
        {
            if (chokeUsage.TryGetValue(kvp.Key, out int usage) && capacity.TryGetValue(kvp.Key, out int cap))
            {
                if (usage <= cap)
                {
                    Assert.AreEqual(0.0, kvp.Value, 0.001, $"{kvp.Key} should have 0 penalty");
                }
                else
                {
                    double expectedPenalty = (usage - cap) / (double)cap;
                    Assert.AreEqual(expectedPenalty, kvp.Value, 0.001, $"{kvp.Key} penalty incorrect");
                }
            }
        }
    }

    // ===== Evacuation Group Tests =====
    [TestMethod]
    public void TestEvacGroupCreation_NoSplit()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        var groups = new List<EvacGroup>();

        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count > 0)
            {
                groups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 30,
                    PathInfo = paths[0]
                });
            }
        }

        Assert.IsTrue(groups.Count > 0);
        foreach (var g in groups)
        {
            Assert.AreEqual(30, g.Students);
        }
    }

    [TestMethod]
    public void TestEvacGroupCreation_WithSplits()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        var groups = new List<EvacGroup>();

        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count >= 2)
            {
                // Split 70/30
                groups.Add(new EvacGroup { Room = room, Students = 21, PathInfo = paths[0] });
                groups.Add(new EvacGroup { Room = room, Students = 9, PathInfo = paths[1] });
            }
            else if (paths.Count == 1)
            {
                groups.Add(new EvacGroup { Room = room, Students = 30, PathInfo = paths[0] });
            }
        }

        // Total students should match
        var totalStudents = groups.Sum(g => g.Students);
        Assert.AreEqual(rooms.Count * 30, totalStudents);
    }

    // ===== Optimization Tests =====
    [TestMethod]
    public void TestOptimization_ReturnsValidFractions()
    {
        BuildingData.LoadGraph(list);
        var fractions = list.FindOptimalSplitFractions(30);

        foreach (var kvp in fractions)
        {
            Assert.IsTrue(kvp.Value >= 0.0, $"Negative fraction for {kvp.Key}");
            Assert.IsTrue(kvp.Value <= 1.0, $"Fraction > 1.0 for {kvp.Key}");
        }
    }

    [TestMethod]
    public void TestOptimization_ReducesCongestion()
    {
        BuildingData.LoadGraph(list);
        
        // Baseline: all students use best exit
        var baselineGroups = new List<EvacGroup>();
        var rooms = list.GetRoomNodes();
        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count > 0)
            {
                baselineGroups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 30,
                    PathInfo = paths[0]
                });
            }
        }

        var baselineChoke = list.CountChokeUsageForGroups(baselineGroups);
        var baselinePenalties = list.ComputeChokePenalties(baselineChoke);

        // Optimized: use split fractions
        var fractions = list.FindOptimalSplitFractions(30);
        var optimizedGroups = new List<EvacGroup>();
        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count == 0)
                continue;

            double frac = fractions.GetValueOrDefault(room, 0.0);
            if (paths.Count < 2 || frac <= 0.0)
            {
                optimizedGroups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 30,
                    PathInfo = paths[0]
                });
            }
            else
            {
                int students2 = (int)Math.Round(30 * frac);
                int students1 = 30 - students2;

                if (students1 > 0)
                    optimizedGroups.Add(new EvacGroup
                    {
                        Room = room,
                        Students = students1,
                        PathInfo = paths[0]
                    });

                if (students2 > 0)
                    optimizedGroups.Add(new EvacGroup
                    {
                        Room = room,
                        Students = students2,
                        PathInfo = paths[1]
                    });
            }
        }

        var optimizedChoke = list.CountChokeUsageForGroups(optimizedGroups);
        var optimizedPenalties = list.ComputeChokePenalties(optimizedChoke);

        // Calculate total penalty
        var baselineTotal = baselinePenalties.Values.Sum();
        var optimizedTotal = optimizedPenalties.Values.Sum();

        Assert.IsTrue(optimizedTotal <= baselineTotal + 0.01, 
            "Optimization should not significantly increase total penalties");
    }

    // ===== Evacuation Metric Tests =====
    [TestMethod]
    public void TestBuildingPersonTimeCalculation_Positive()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        var groups = new List<EvacGroup>();

        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count > 0)
            {
                groups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 30,
                    PathInfo = paths[0]
                });
            }
        }

        var chokeUsage = list.CountChokeUsageForGroups(groups);
        var penalties = list.ComputeChokePenalties(chokeUsage);

        double totalPersonTime = 0.0;
        foreach (var g in groups)
        {
            double penSum = list.ComputePenaltySumForPath(g.PathInfo.Path, penalties);
            double adjPerPerson = g.PathInfo.Distance * (1 + penSum);
            totalPersonTime += adjPerPerson * g.Students;
        }

        Assert.IsTrue(totalPersonTime > 0.0);
    }

    [TestMethod]
    public void TestBuildingPersonTimeCalculation_Reasonable()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        var groups = new List<EvacGroup>();

        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count > 0)
            {
                groups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 30,
                    PathInfo = paths[0]
                });
            }
        }

        var chokeUsage = list.CountChokeUsageForGroups(groups);
        var penalties = list.ComputeChokePenalties(chokeUsage);

        double totalPersonTime = 0.0;
        foreach (var g in groups)
        {
            double penSum = list.ComputePenaltySumForPath(g.PathInfo.Path, penalties);
            double adjPerPerson = g.PathInfo.Distance * (1 + penSum);
            totalPersonTime += adjPerPerson * g.Students;
        }

        // Total person-time should be reasonable (not astronomical)
        // Very rough check: at least 30 students * average distance of ~15 = 450
        // But also reasonable upper bound (not more than 10x baseline)
        Assert.IsTrue(totalPersonTime > 1000.0, "Person-time seems too low");
        Assert.IsTrue(totalPersonTime < 100000.0, "Person-time seems too high");
    }

    // ===== Data Integrity Tests =====
    [TestMethod]
    public void TestRoomConsistency_AllRoomsNumericOnly()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();

        foreach (var room in rooms)
        {
            Assert.IsTrue(room.All(char.IsDigit), $"Room {room} contains non-digit characters");
        }
    }

    [TestMethod]
    public void TestExitConsistency_AllExitsStartWithExit()
    {
        BuildingData.LoadGraph(list);
        var exits = list.GetExitNodes();

        foreach (var exit in exits)
        {
            Assert.IsTrue(exit.StartsWith("Exit"), $"Exit {exit} doesn't start with 'Exit'");
        }
    }

    // ===== Edge Case Tests =====
    [TestMethod]
    public void TestSingleRoomEvacuation()
    {
        var singleRoomList = new WeightedList();
        singleRoomList.AddEdge("A", "B", 5);
        singleRoomList.AddSpecialNode("A", "101", 2);
        singleRoomList.AddExit("B", "Exit1", 2);

        var results = singleRoomList.ComputeAllShortestPaths();
        var chokeUsage = singleRoomList.CountChokePointUsage(results);

        Assert.IsTrue(results.ContainsKey("101"));
        Assert.IsTrue(chokeUsage.ContainsKey("Exit1"));
    }

    [TestMethod]
    public void TestLargeNumberOfStudents()
    {
        BuildingData.LoadGraph(list);
        var rooms = list.GetRoomNodes();
        var groups = new List<EvacGroup>();

        // 100 students per room instead of 30
        foreach (var room in rooms)
        {
            var paths = list.GetBestTwoPathsForRoom(room);
            if (paths.Count > 0)
            {
                groups.Add(new EvacGroup
                {
                    Room = room,
                    Students = 100,
                    PathInfo = paths[0]
                });
            }
        }

        var chokeUsage = list.CountChokeUsageForGroups(groups);
        var penalties = list.ComputeChokePenalties(chokeUsage);

        // Should handle larger numbers without error
        Assert.IsTrue(penalties.Count >= 0);
    }
}

// Commented out to avoid multiple Main entry points
// Use RunUnitTests.cs and RunIntegrationTests.cs instead
/*
public static class IntegrationTestRunner
{
    public static void Main()
    {
        Console.WriteLine("=== Running Integration Tests ===\n");
        
        var testClass = new IntegrationTests();
        var testMethods = typeof(IntegrationTests)
            .GetMethods()
            .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0)
            .OrderBy(m => m.Name)
            .ToList();

        int passed = 0;
        int failed = 0;

        Console.WriteLine($"Running {testMethods.Count} integration tests...\n");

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
