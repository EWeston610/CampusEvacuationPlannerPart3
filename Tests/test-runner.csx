// Simple test runner using dotnet script
// Usage: dotnet script test-runner.csx

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

void RunTests(Type testClass, string testClassName)
{
    Console.WriteLine($"\n========================================");
    Console.WriteLine($"Running {testClassName}");
    Console.WriteLine($"========================================\n");

    var testMethods = testClass
        .GetMethods()
        .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0)
        .OrderBy(m => m.Name)
        .ToList();

    int passed = 0;
    int failed = 0;

    Console.WriteLine($"Found {testMethods.Count} tests\n");

    var instance = Activator.CreateInstance(testClass);

    foreach (var method in testMethods)
    {
        try
        {
            method.Invoke(instance, null);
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

    Console.WriteLine($"\nResults: {passed} passed, {failed} failed\n");
}

Console.WriteLine("Evacuation System Test Suite");
Console.WriteLine("============================\n");

RunTests(typeof(WeightedListTests), "WeightedListTests");
RunTests(typeof(IntegrationTests), "IntegrationTests");
