using System;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Net.Http;

namespace AsyncPatternDemo.Patterns;

/// <summary>
/// Demonstrates basic async/await patterns and Task-based operations
/// </summary>
public class BasicAsyncPatterns
{
    public async Task RunAllDemosAsync()
    {
        Console.WriteLine("\n=== BASIC ASYNC PATTERNS ===\n");
        
        await SimpleAsyncAwaitDemo();
        await TaskBasedOperationsDemo();
        await ValueTaskDemo();
        await AsyncMethodReturningValueDemo();
    }

    /// <summary>
    /// Demonstrates simple async/await pattern
    /// </summary>
    public async Task SimpleAsyncAwaitDemo()
    {
        Console.WriteLine("1. Simple Async/Await Demo");
        Console.WriteLine("   Simulating a database query...");
        
        var sw = Stopwatch.StartNew();
        var result = await SimulateDatabaseQueryAsync("SELECT * FROM Users");
        sw.Stop();
        
        Console.WriteLine($"   Result: {result}");
        Console.WriteLine($"   Time taken: {sw.ElapsedMilliseconds}ms\n");
    }

    /// <summary>
    /// Demonstrates different Task-based operations
    /// </summary>
    public async Task TaskBasedOperationsDemo()
    {
        Console.WriteLine("2. Task-Based Operations Demo");
        
        // Task.Run - offload CPU-bound work
        var computeTask = Task.Run(() =>
        {
            Console.WriteLine("   Computing intensive calculation on thread pool...");
            Thread.Sleep(500);
            return 42 * 42;
        });
        
        // Task.Delay - non-blocking delay
        var delayTask = Task.Delay(300);
        
        // Wait for both
        await Task.WhenAll(computeTask, delayTask);
        Console.WriteLine($"   Computation result: {computeTask.Result}");
        Console.WriteLine($"   Both tasks completed!\n");
    }

    /// <summary>
    /// Demonstrates ValueTask for reducing allocations
    /// </summary>
    public async Task ValueTaskDemo()
    {
        Console.WriteLine("3. ValueTask Demo (Allocation Optimization)");
        Console.WriteLine("   Checking cache...");
        
        // First call - cache miss (async path)
        var result1 = await GetFromCacheAsync("key1");
        Console.WriteLine($"   First call: {result1}");
        
        // Second call - cache hit (synchronous path, no allocation)
        var result2 = await GetFromCacheAsync("key1");
        Console.WriteLine($"   Second call (cached): {result2}\n");
    }

    /// <summary>
    /// Demonstrates async method returning a value
    /// </summary>
    public async Task AsyncMethodReturningValueDemo()
    {
        Console.WriteLine("4. Async Method Returning Value");
        Console.WriteLine("   Fetching user data...");
        
        var user = await GetUserAsync(123);
        Console.WriteLine($"   User: {user}\n");
    }

    // Helper methods
    private async Task<string> SimulateDatabaseQueryAsync(string query)
    {
        await Task.Delay(500); // Simulate network latency
        return $"Query executed: {query} (100 rows returned)";
    }

    private static Dictionary<string, string> _cache = new();
    
    private async ValueTask<string> GetFromCacheAsync(string key)
    {
        if (_cache.TryGetValue(key, out var value))
        {
            // Synchronous path - returns immediately without allocation
            return value;
        }
        
        // Async path - simulate fetching from database
        await Task.Delay(200);
        var result = $"Data for {key}";
        _cache[key] = result;
        return result;
    }

    private async Task<string> GetUserAsync(int userId)
    {
        await Task.Delay(300);
        return $"User #{userId}: John Doe";
    }
}
