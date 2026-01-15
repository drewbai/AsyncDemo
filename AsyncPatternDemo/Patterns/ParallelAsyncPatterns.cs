using System;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;

namespace AsyncPatternDemo.Patterns;

/// <summary>
/// Demonstrates parallel execution patterns with async/await
/// </summary>
public class ParallelAsyncPatterns
{
    public async Task RunAllDemosAsync()
    {
        Console.WriteLine("\n=== PARALLEL ASYNC PATTERNS ===\n");
        
        await WhenAllDemo();
        await WhenAnyDemo();
        await ParallelForEachAsyncDemo();
        await ConcurrencyLimitDemo();
    }

    /// <summary>
    /// Demonstrates Task.WhenAll for concurrent operations
    /// </summary>
    public async Task WhenAllDemo()
    {
        Console.WriteLine("1. Task.WhenAll Demo - Execute Multiple Tasks Concurrently");
        
        var sw = Stopwatch.StartNew();
        
        // Sequential execution (SLOW)
        Console.WriteLine("   Sequential execution:");
        var seq1 = await FetchDataAsync("API 1", 500);
        var seq2 = await FetchDataAsync("API 2", 500);
        var seq3 = await FetchDataAsync("API 3", 500);
        Console.WriteLine($"   Sequential time: {sw.ElapsedMilliseconds}ms");
        
        // Parallel execution (FAST)
        sw.Restart();
        Console.WriteLine("\n   Parallel execution:");
        var tasks = new[]
        {
            FetchDataAsync("API 1", 500),
            FetchDataAsync("API 2", 500),
            FetchDataAsync("API 3", 500)
        };
        
        var results = await Task.WhenAll(tasks);
        Console.WriteLine($"   Parallel time: {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"   Results: {string.Join(", ", results)}\n");
    }

    /// <summary>
    /// Demonstrates Task.WhenAny for racing operations
    /// </summary>
    public async Task WhenAnyDemo()
    {
        Console.WriteLine("2. Task.WhenAny Demo - Race Multiple Operations");
        Console.WriteLine("   Racing 3 servers to get fastest response...");
        
        var tasks = new[]
        {
            FetchDataAsync("Server 1", 800),
            FetchDataAsync("Server 2", 300),
            FetchDataAsync("Server 3", 600)
        };
        
        var completedTask = await Task.WhenAny(tasks);
        Console.WriteLine($"   Fastest response: {completedTask.Result}");
        
        // Wait for remaining tasks to complete (good practice)
        await Task.WhenAll(tasks);
        Console.WriteLine($"   All tasks completed\n");
    }

    /// <summary>
    /// Demonstrates async parallel processing of collections
    /// </summary>
    public async Task ParallelForEachAsyncDemo()
    {
        Console.WriteLine("3. Parallel ForEach Async Demo");
        
        var urls = Enumerable.Range(1, 5).Select(i => $"https://api.example.com/item/{i}").ToList();
        
        var sw = Stopwatch.StartNew();
        var tasks = urls.Select(url => ProcessUrlAsync(url));
        var results = await Task.WhenAll(tasks);
        sw.Stop();
        
        Console.WriteLine($"   Processed {results.Length} URLs in {sw.ElapsedMilliseconds}ms");
        foreach (var result in results)
        {
            Console.WriteLine($"   - {result}");
        }
        Console.WriteLine();
    }

    /// <summary>
    /// Demonstrates limiting concurrency using SemaphoreSlim
    /// </summary>
    public async Task ConcurrencyLimitDemo()
    {
        Console.WriteLine("4. Concurrency Limit Demo - Throttling Parallel Requests");
        Console.WriteLine("   Processing 10 items with max 3 concurrent operations...");
        
        var items = Enumerable.Range(1, 10).ToList();
        var semaphore = new SemaphoreSlim(3, 3); // Max 3 concurrent
        
        var sw = Stopwatch.StartNew();
        var tasks = items.Select(async item =>
        {
            await semaphore.WaitAsync();
            try
            {
                Console.WriteLine($"   [Thread {Environment.CurrentManagedThreadId}] Processing item {item}");
                await Task.Delay(500);
                return $"Item {item} processed";
            }
            finally
            {
                semaphore.Release();
            }
        });
        
        var results = await Task.WhenAll(tasks);
        sw.Stop();
        
        Console.WriteLine($"   Completed in {sw.ElapsedMilliseconds}ms");
        Console.WriteLine($"   (Would take ~{items.Count * 500}ms without throttling)\n");
    }

    // Helper methods
    private async Task<string> FetchDataAsync(string source, int delayMs)
    {
        await Task.Delay(delayMs);
        return $"Data from {source}";
    }

    private async Task<string> ProcessUrlAsync(string url)
    {
        await Task.Delay(200);
        return $"Processed: {url}";
    }
}
