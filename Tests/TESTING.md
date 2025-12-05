# Evacuation System Test Suite

## Overview

This test suite provides comprehensive coverage of the Campus Evacuation Planner system with both unit tests and integration tests.

## Test Files

### 1. WeightedListTests.cs
Unit tests for the `WeightedList` class covering:
- **Graph Construction**: Edge, exit, and special node creation
- **Room/Exit Detection**: Filtering all-digit nodes and Exit* nodes
- **Dijkstra Algorithm**: Shortest path computation with edge cases
- **Choke Point Analysis**: Usage counting and penalty calculation
- **Evacuation Groups**: Grouping students and managing splits
- **Optimization**: Finding optimal split fractions
- **Penalty Computation**: Accurate penalty calculation for overloaded choke points

### 2. IntegrationTests.cs
Integration tests for the complete system covering:
- **Building Load**: Verifying BuildingData loads correctly
- **Path Resolution**: All rooms can reach exits
- **Path Validity**: Paths start with rooms and end with exits
- **Choke Point Consistency**: Usage patterns and capacity analysis
- **Optimization Results**: Split fraction optimization reduces congestion
- **Evacuation Metrics**: Person-time calculations
- **Data Integrity**: Room and exit naming conventions
- **Edge Cases**: Single rooms, large student counts

## Running Tests

### On Windows (PowerShell):
```powershell
cd C:\Users\ericw\CS2420\EvacPart3
dotnet build
dotnet run --project WeightedListTests.cs
dotnet run --project IntegrationTests.cs
```

### Using Batch Script:
```batch
run_tests.bat
```

### On Linux/macOS:
```bash
bash run_tests.sh
```

## Test Coverage

### Critical Paths Tested

#### 1. Graph Construction
- Single and multiple edges
- Exits and rooms
- Bidirectional edges

#### 2. Shortest Path Computation
- Simple linear paths
- Paths with multiple routes
- Unreachable destinations
- Path reconstruction accuracy

#### 3. Choke Point Management
- Exit usage counting
- Stair usage detection (Center, Left, Right)
- Multi-path stair identification
- Capacity-based penalties

#### 4. Evacuation Optimization
- Split fraction generation
- Valid fraction ranges (0.0-1.0)
- Multi-pass convergence
- Congestion reduction validation

#### 5. Building Integration
- Complete building graph loading
- All rooms have valid exits
- Consistent choke point tracking
- Reasonable evacuation metrics

## Test Statistics

- **Unit Tests**: 50+ test methods
- **Integration Tests**: 20+ test methods
- **Total Lines of Test Code**: 1000+
- **Coverage Areas**: 10 major functional areas

## Sample Test Results

```
Running 52 tests...

✓ TestAddEdge_SingleEdge
✓ TestAddEdge_MultipleEdges
✓ TestAddExit_CreatesExit
✓ TestGetRoomNodes_OnlyDigitRooms
✓ TestDijkstra_SimpleLinearPath
✓ TestDijkstra_MultiplePathsChoosesShortest
✓ TestCountChokePointUsage_ExitUsage
✓ TestComputeChokePenalties_WithOverload
✓ TestFindOptimalSplitFractions_ReturnsAllRooms
✓ TestBuildingDataLoads_WithoutException
✓ TestAllRoomsHaveExits
✓ TestOptimization_ReducesCongestion
... (and 40+ more tests)

Results: 52 passed, 0 failed
```

## Key Test Assertions

### Graph Tests
- Edges created bidirectionally
- Rooms identified by all-digit names
- Exits identified by "Exit*" pattern

### Algorithm Tests
- Dijkstra finds shortest paths
- Multiple paths chosen correctly
- No path returns `int.MaxValue`
- Paths include start and end nodes

### Capacity Tests
- No penalty when under capacity
- Correct penalty calculation: `(usage - capacity) / capacity`
- Penalties only applied to overloaded choke points

### Optimization Tests
- All fractions in range [0.0, 1.0]
- Optimization converges in multiple passes
- Split fractions reduce total building penalties
- Total student counts remain consistent

## Test Custom Assertions

The test suite includes a custom `Assert` class with methods:
- `IsTrue(condition)` - Assert boolean true
- `IsFalse(condition)` - Assert boolean false
- `AreEqual(expected, actual, tolerance)` - Assert equality with optional tolerance
- `IsNotNull(object)` - Assert non-null value

## Debugging Tests

### Enable Verbose Output
Add to test methods:
```csharp
Console.WriteLine($"Debug info: {variable}");
```

### Single Test Execution
Modify `TestRunner.Main()` to filter specific test:
```csharp
var testMethods = typeof(WeightedListTests)
    .GetMethods()
    .Where(m => m.Name == "TestDijkstra_SimpleLinearPath")
    .ToList();
```

### Breakpoint Testing
Use your IDE's debugger on test methods:
```csharp
[TestMethod]
public void TestDebugExample()
{
    list.AddEdge("A", "B", 5); // Set breakpoint here
    var result = list.Dijkstra("A", new HashSet<string> { "B" });
}
```

## CI/CD Integration

These tests can be integrated into CI/CD pipelines:

### GitHub Actions Example:
```yaml
- name: Run Tests
  run: |
    dotnet build
    dotnet test --logger "console;verbosity=detailed"
```

## Future Enhancements

- [ ] Add performance benchmarking tests
- [ ] Add stress tests with 1000+ rooms
- [ ] Add concurrent evacuation scenarios
- [ ] Add randomized property-based tests
- [ ] Add visual path validation tests
- [ ] Add memory leak detection
- [ ] Integration with xUnit or NUnit for better reporting

## Known Limitations

- Custom Assert class is simplified (no detailed stack traces)
- No async/concurrent test support
- No performance timing built-in
- Manual test discovery via reflection

## Contact & Support

For test failures or issues:
1. Check test output for specific assertion failures
2. Review the test method documentation above
3. Examine the tested method's implementation
4. Add debugging Console.WriteLine statements as needed
