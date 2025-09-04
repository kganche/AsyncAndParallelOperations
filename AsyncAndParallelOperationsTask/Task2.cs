using System.Diagnostics;

namespace AsyncAndParallelOperationsTask;

public static class Task2
{
    public static void Run()
    {
        Console.WriteLine("=== Task 2 ===");

        var numbers = Enumerable.Range(1, 1000000).ToList();

        Measure("Sequential", () =>
        {
            foreach (var n in numbers)
            {
                Math.Sqrt(n);
            }
        });

        Measure("Parallel.ForEach", () =>
        {
            Parallel.ForEach(numbers, n => Math.Sqrt(n));
        });

        Measure("Task.Run", () =>
        {
            var tasks = numbers.Select(n => Task.Run(() => Math.Sqrt(n))).ToArray();
            Task.WaitAll(tasks);
        });

        Measure("Parallel with MaxDegreeOfParallelism = 4", () =>
        {
            var options = new ParallelOptions { MaxDegreeOfParallelism = 4 };
            Parallel.ForEach(numbers, options, n => Math.Sqrt(n));
        });

    }

    private static void Measure(string label, Action action)
    {
        var sw = Stopwatch.StartNew();
        action();
        sw.Stop();
        Console.WriteLine($"{label} took {sw.ElapsedMilliseconds} ms");
    }
}
