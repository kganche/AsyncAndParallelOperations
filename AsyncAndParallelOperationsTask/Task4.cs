using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace AsyncAndParallelOperationsTask;

public static class Task4
{
    private static readonly List<string> queries =
    [
        "WAITFOR DELAY '00:00:02'; SELECT 1",
        "WAITFOR DELAY '00:00:02'; SELECT 2",
        "WAITFOR DELAY '00:00:02'; SELECT 3"
    ];

    private const string connectionString = "Server=localhost\\SQLEXPRESS;Database=CarDealership;Integrated Security=true; TrustServerCertificate=true";

    public static async Task Run()
    {
        Console.WriteLine("=== Task 4 ===");

        await MeasureAsync("Task.WhenAll SQL", async () =>
        {
            var tasks = queries.Select(q => ExecuteQueryAsync(q));
            await Task.WhenAll(tasks);
        });

        await MeasureAsync("Parallel.ForEach SQL", async () =>
        {
            var tasks = new List<Task>();
            Parallel.ForEach(queries, query =>
            {
                tasks.Add(Task.Run(async () =>
                {
                    await ExecuteQueryAsync(query);
                }));
            });

            await Task.WhenAll(tasks);
        });
    }

    private static async Task ExecuteQueryAsync(string query)
    {
        using var conn = new SqlConnection(connectionString);
        using var cmd = new SqlCommand(query, conn);
        await conn.OpenAsync();
        await cmd.ExecuteReaderAsync();
    }

    private static async Task MeasureAsync(string label, Func<Task> action)
    {
        var sw = Stopwatch.StartNew();
        await action();
        sw.Stop();
        Console.WriteLine($"{label} took {sw.ElapsedMilliseconds} ms");
    }
}
