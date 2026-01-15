using System;
using System.Threading.Tasks;
using System.Diagnostics;

namespace AsyncPatternDemo.AntiPatterns;

/// <summary>
/// Demonstrates common async anti-patterns and how to avoid them
/// </summary>
public class CommonAsyncMistakes
{
    public async Task RunAllDemosAsync()
    {
        Console.WriteLine("\n=== COMMON ASYNC ANTI-PATTERNS ===\n");
        
        DemonstrateAsyncVoidProblem();
        await DemonstrateBlockingOnAsyncCode();
        await DemonstrateFireAndForgetProblem();
        await DemonstrateSyncOverAsyncProblem();
    }

    /// <summary>
    /// ANTI-PATTERN: async void (except for event handlers)
    /// </summary>
    public void DemonstrateAsyncVoidProblem()
    {
        Console.WriteLine("1. ANTI-PATTERN: async void");
        Console.WriteLine("   ❌ BAD: async void methods can't be awaited and swallow exceptions");
        Console.WriteLine("   ✅ GOOD: Use async Task instead");
        
        Console.WriteLine("\n   Calling async void method...");
        AsyncVoidMethodBad(); // Can't await, exceptions get lost!
        
        Console.WriteLine("   Main thread continues immediately (bad!)");
        Thread.Sleep(600); // Have to do this hack to see the result
        
        Console.WriteLine("\n   Calling async Task method...");
        var task = AsyncTaskMethodGood();
        Console.WriteLine("   Can properly await this");
        task.Wait(); // Properly wait for completion
        Console.WriteLine();
    }

    // ❌ BAD: async void
    private async void AsyncVoidMethodBad()
    {
        await Task.Delay(500);
        Console.WriteLine("   async void completed (you might miss this!)");
        // If this throws, the exception can't be caught by the caller!
    }

    // ✅ GOOD: async Task
    private async Task AsyncTaskMethodGood()
    {
        await Task.Delay(500);
        Console.WriteLine("   async Task completed (properly awaited)");
    }

    /// <summary>
    /// ANTI-PATTERN: Blocking on async code with .Result or .Wait()
    /// </summary>
    public async Task DemonstrateBlockingOnAsyncCode()
    {
        Console.WriteLine("2. ANTI-PATTERN: Blocking on async code");
        Console.WriteLine("   ❌ BAD: Using .Result or .Wait() can cause deadlocks");
        Console.WriteLine("   ✅ GOOD: Use await");
        
        var sw = Stopwatch.StartNew();
        
        // ❌ BAD: Blocking (risks deadlock, wastes thread)
        Console.WriteLine("\n   Bad approach - blocking with .Result:");
        var result1 = FetchDataAsync().Result; // Blocks the thread!
        Console.WriteLine($"   Result: {result1}, Time: {sw.ElapsedMilliseconds}ms");
        
        sw.Restart();
        
        // ✅ GOOD: Using await (non-blocking)
        Console.WriteLine("\n   Good approach - using await:");
        var result2 = await FetchDataAsync(); // Doesn't block!
        Console.WriteLine($"   Result: {result2}, Time: {sw.ElapsedMilliseconds}ms");
        Console.WriteLine();
    }

    /// <summary>
    /// ANTI-PATTERN: Fire-and-forget without handling exceptions
    /// </summary>
    public async Task DemonstrateFireAndForgetProblem()
    {
        Console.WriteLine("3. ANTI-PATTERN: Fire-and-forget");
        Console.WriteLine("   ❌ BAD: Ignoring async tasks - exceptions get lost");
        Console.WriteLine("   ✅ GOOD: Either await or properly handle exceptions");
        
        // ❌ BAD: Fire and forget
        Console.WriteLine("\n   Bad approach - fire and forget:");
        _ = FireAndForgetOperationBad(); // Exception will be lost!
        
        await Task.Delay(600);
        
        // ✅ GOOD: Properly handle background work
        Console.WriteLine("\n   Good approach - track background work:");
        await FireAndForgetOperationGood();
        Console.WriteLine();
    }

    // ❌ BAD
    private async Task FireAndForgetOperationBad()
    {
        await Task.Delay(500);
        throw new Exception("This exception will be lost!");
    }

    // ✅ GOOD: Explicitly handle fire-and-forget
    private Task FireAndForgetOperationGood()
    {
        return Task.Run(async () =>
        {
            try
            {
                await Task.Delay(500);
                Console.WriteLine("   Background work completed safely");
                // Or log exceptions properly
            }
            catch (Exception ex)
            {
                Console.WriteLine($"   Exception handled: {ex.Message}");
            }
        });
    }

    /// <summary>
    /// ANTI-PATTERN: Sync-over-async (using Task.Run for everything)
    /// </summary>
    public async Task DemonstrateSyncOverAsyncProblem()
    {
        Console.WriteLine("4. ANTI-PATTERN: Sync-over-async / Async-over-sync");
        Console.WriteLine("   ❌ BAD: Wrapping synchronous code in Task.Run unnecessarily");
        Console.WriteLine("   ✅ GOOD: Use Task.Run only for CPU-bound work in async context");
        
        // ❌ BAD: Unnecessary Task.Run for I/O
        Console.WriteLine("\n   Bad approach - Task.Run for I/O:");
        var sw = Stopwatch.StartNew();
        var result1 = await Task.Run(async () => await FetchDataAsync()); // Wasteful!
        Console.WriteLine($"   Result: {result1}, Time: {sw.ElapsedMilliseconds}ms (wasted thread pool thread)");
        
        // ✅ GOOD: Direct await for I/O
        sw.Restart();
        Console.WriteLine("\n   Good approach - direct await for I/O:");
        var result2 = await FetchDataAsync(); // Efficient!
        Console.WriteLine($"   Result: {result2}, Time: {sw.ElapsedMilliseconds}ms (efficient)");
        
        // ✅ GOOD: Task.Run for CPU-bound in async method
        Console.WriteLine("\n   Good approach - Task.Run for CPU-bound work:");
        var result3 = await Task.Run(() => ExpensiveCalculation());
        Console.WriteLine($"   Calculation result: {result3}");
        Console.WriteLine();
    }

    // Helper methods
    private async Task<string> FetchDataAsync()
    {
        await Task.Delay(500);
        return "Data fetched";
    }

    private int ExpensiveCalculation()
    {
        // Simulate CPU-bound work
        int result = 0;
        for (int i = 0; i < 10000000; i++)
        {
            result += i;
        }
        return result;
    }
}
