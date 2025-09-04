using System.Diagnostics;

namespace AsyncAndParallelOperationsTask;

public static class Task1
{
    public static async Task Run()
    {
        Console.WriteLine("=== Task 1 ===");

        var stopwatch = Stopwatch.StartNew();
        SynchronousOperation();
        SynchronousOperation();
        stopwatch.Stop();
        Console.WriteLine($"Synchronous time: {stopwatch.ElapsedMilliseconds} ms");

        stopwatch.Restart();
        await AsynchronousOperation();
        await AsynchronousOperation();
        stopwatch.Stop();
        Console.WriteLine($"Async sequential time: {stopwatch.ElapsedMilliseconds} ms");

        stopwatch.Restart();
        var task1 = AsynchronousOperation();
        var task2 = AsynchronousOperation();
        await Task.WhenAll(task1, task2);
        stopwatch.Stop();
        Console.WriteLine($"Async parallel time: {stopwatch.ElapsedMilliseconds} ms");

    }

    private static void SynchronousOperation()
    {
        Thread.Sleep(3000);
    }

    private static async Task AsynchronousOperation()
    {
        await Task.Delay(3000);
    }
}
