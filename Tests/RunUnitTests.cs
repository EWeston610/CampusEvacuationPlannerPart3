using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

// This file is intentionally separate from Program.cs
// It can be compiled separately: csc /target:exe RunUnitTests.cs WeightedListTests.cs WeightedList.cs BuildingData.cs

// When running integrated tests, execute in PowerShell:
// dotnet build; ./bin/Debug/net9.0/ABETFINAL.exe
// Then separately: csc /target:exe RunUnitTests.exe RunUnitTests.cs WeightedListTests.cs WeightedList.cs BuildingData.cs && ./RunUnitTests.exe

partial class RunUnitTests
{
    public static void RunAllTests()
    {
        var testMethods = typeof(WeightedListTests)
            .GetMethods()
            .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0)
            .OrderBy(m => m.Name)
            .ToList();

        int passed = 0;
        int failed = 0;

        Console.WriteLine($"========================================");
        Console.WriteLine($"Running {testMethods.Count} Unit Tests");
        Console.WriteLine($"========================================\n");

        foreach (var method in testMethods)
        {
            // Create a fresh instance per test to avoid state leakage between tests
            var testClass = Activator.CreateInstance(typeof(WeightedListTests));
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
                {
                    var innerEx = ex.InnerException;
                    Console.WriteLine($"  Error: {innerEx.Message}");
                }
                else
                {
                    Console.WriteLine($"  Error: {ex.Message}");
                }
                failed++;
            }
        }

        Console.WriteLine($"\n========================================");
        Console.WriteLine($"Results: {passed} passed, {failed} failed");
        Console.WriteLine($"========================================");
        
        if (failed > 0)
            Environment.Exit(1);
    }
}
