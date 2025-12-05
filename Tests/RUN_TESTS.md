# Running Tests

Since this is a single executable project, we've created standalone test files that define the test classes. Here are the ways to run the tests:

## Option 1: Run All Tests with Main Program

Simply run the main program which now calls the test infrastructure:

```powershell
cd C:\Users\ericw\CS2420\EvacPart3
dotnet run
```

## Option 2: Manual Test Compilation (Advanced)

If you want to run tests separately, you can compile them independently:

```powershell
# Compile unit tests
csc /target:exe /out:RunUnitTests.exe `
  RunUnitTests.cs `
  WeightedListTests.cs `
  WeightedList.cs `
  BuildingData.cs

# Run unit tests
.\RunUnitTests.exe
```

```powershell
# Compile integration tests
csc /target:exe /out:RunIntegrationTests.exe `
  RunIntegrationTests.cs `
  IntegrationTests.cs `
  WeightedList.cs `
  BuildingData.cs

# Run integration tests
.\RunIntegrationTests.exe
```

## Test Files Overview

- **WeightedListTests.cs** - Unit tests for the WeightedList class (50+ tests)
- **IntegrationTests.cs** - Integration tests for the complete system (20+ tests)  
- **RunUnitTests.cs** - Test runner for unit tests (can be compiled separately)
- **RunIntegrationTests.cs** - Test runner for integration tests (can be compiled separately)

## Test Coverage

The test suite covers:

1. **Graph Construction**
   - Edge creation
   - Exit node creation
   - Room node creation

2. **Graph Algorithms**
   - Dijkstra shortest path
   - Path reconstruction
   - Multiple exit routing

3. **Choke Point Analysis**
   - Usage counting
   - Penalty calculation
   - Overload detection

4. **Evacuation Optimization**
   - Split fraction calculation
   - Multi-pass convergence
   - Congestion reduction

5. **Data Integrity**
   - Building data loading
   - Room/exit consistency
   - Path validity

6. **Edge Cases**
   - No path scenarios
   - Single room evacuation
   - Large student counts

## Expected Test Results

All tests should pass with output like:

```
========================================
Running 50 Unit Tests
========================================

✓ TestAddEdge_SingleEdge
✓ TestAddEdge_MultipleEdges
✓ TestAddExit_CreatesExit
... (47 more tests)

========================================
Results: 50 passed, 0 failed
========================================
```

## Troubleshooting

If tests fail:

1. Check that all source files are present:
   - WeightedList.cs
   - BuildingData.cs
   - WeightedListTests.cs
   - IntegrationTests.cs

2. Verify the project builds:
   ```powershell
   dotnet build
   ```

3. Check individual test output for assertion errors

4. Add Debug.WriteLine statements in failing test methods for more information

## Test Architecture

The test infrastructure uses:

- **Custom TestMethodAttribute** - Marks test methods (similar to [TestMethod] in MSTest)
- **Custom Assert class** - Provides assertion methods (IsTrue, AreEqual, IsNotNull, etc.)
- **Reflection-based test discovery** - Finds and invokes all marked test methods
- **Exception-based assertion** - Throws AssertionException on test failures

This approach makes tests portable without external dependencies on xUnit or NUnit.
