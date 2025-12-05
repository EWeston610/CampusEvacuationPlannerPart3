using System;
using System.Collections.Generic;
using System.Linq;

class RunIntegrationTests
{
    static void Main()
    {
        var testClass = new IntegrationTests();
        var testMethods = typeof(IntegrationTests)
            .GetMethods()
            .Where(m => m.GetCustomAttributes(typeof(TestMethodAttribute), false).Length > 0)
            .OrderBy(m => m.Name)
            .ToList();

        int passed = 0;
        int failed = 0;

        Console.WriteLine($"========================================");
        Console.WriteLine($"Running {testMethods.Count} Integration Tests");
        Console.WriteLine($"========================================\n");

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

        Console.WriteLine($"\n========================================");
        Console.WriteLine($"Results: {passed} passed, {failed} failed");
        Console.WriteLine($"========================================");
        Environment.Exit(failed > 0 ? 1 : 0);
    }
}
