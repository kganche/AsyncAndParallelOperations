using System.Diagnostics;
using System.Net.Http;

namespace AsyncAndParallelOperationsTask;

public static class Task3
{

    private static readonly List<string> urls = new()
    {
        "https://www.amazon.com",
        "https://www.microsoft.com",
        "https://www.github.com"
    };

    public static async Task Run()
    {
        Console.WriteLine("=== Task 3 ===");

        var client = new HttpClient();

        await MeasureAsync("Task.WhenAll", async () =>
        {
            var tasks = urls.Select(url => client.GetStringAsync(url));
            await Task.WhenAll(tasks);
        });

        await MeasureAsync("Parallel.ForEach with async", async () =>
        {
            var tasks = new List<Task>();
            Parallel.ForEach(urls, url =>
            {
                tasks.Add(Task.Run(async () =>
                {
                    var content = await client.GetStringAsync(url);
                    Console.WriteLine($"Fetched {url}");
                }));
            });
            
            await Task.WhenAll(tasks);
        });
    }

    private static async Task MeasureAsync(string label, Func<Task> action)
    {
        var sw = Stopwatch.StartNew();
        await action();
        sw.Stop();
        Console.WriteLine($"{label} took {sw.ElapsedMilliseconds} ms");
    }
}
