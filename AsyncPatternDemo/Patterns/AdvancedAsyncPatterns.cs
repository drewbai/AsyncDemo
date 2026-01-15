using System;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;

namespace AsyncPatternDemo.Patterns;

/// <summary>
/// Demonstrates advanced async patterns including cancellation, progress reporting, and error handling
/// </summary>
public class AdvancedAsyncPatterns
{
    public async Task RunAllDemosAsync()
    {
        Console.WriteLine("\n=== ADVANCED ASYNC PATTERNS ===\n");
        
        await CancellationTokenDemo();
        await ProgressReportingDemo();
        await TimeoutPatternDemo();
        await ErrorHandlingDemo();
    }

    /// <summary>
    /// Demonstrates cancellation using CancellationToken
    /// </summary>
    public async Task CancellationTokenDemo()
    {
        Console.WriteLine("1. Cancellation Token Demo");
        
        var cts = new CancellationTokenSource();
        
        // Start a long-running operation
        var task = LongRunningOperationAsync(cts.Token);
        
        // Cancel after 1 second
        await Task.Delay(1000);
        Console.WriteLine("   Requesting cancellation...");
        cts.Cancel();
        
        try
        {
            await task;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("   Operation was cancelled successfully\n");
        }
    }

    /// <summary>
    /// Demonstrates progress reporting pattern
    /// </summary>
    public async Task ProgressReportingDemo()
    {
        Console.WriteLine("2. Progress Reporting Demo");
        
        var progress = new Progress<int>(percent =>
        {
            Console.Write($"\r   Progress: [{new string('=', percent / 5)}{new string(' ', 20 - percent / 5)}] {percent}%");
        });
        
        await ProcessWithProgressAsync(progress);
        Console.WriteLine("\n   Processing complete!\n");
    }

    /// <summary>
    /// Demonstrates timeout pattern
    /// </summary>
    public async Task TimeoutPatternDemo()
    {
        Console.WriteLine("3. Timeout Pattern Demo");
        
        try
        {
            // This will timeout
            Console.WriteLine("   Attempting operation with 500ms timeout...");
            await ExecuteWithTimeoutAsync(SlowOperationAsync(), TimeSpan.FromMilliseconds(500));
            Console.WriteLine("   Operation completed within timeout");
        }
        catch (TimeoutException)
        {
            Console.WriteLine("   Operation timed out!");
        }
        
        try
        {
            // This will succeed
            Console.WriteLine("\n   Attempting operation with 2000ms timeout...");
            await ExecuteWithTimeoutAsync(SlowOperationAsync(), TimeSpan.FromMilliseconds(2000));
            Console.WriteLine("   Operation completed within timeout\n");
        }
        catch (TimeoutException)
        {
            Console.WriteLine("   Operation timed out!\n");
        }
    }

    /// <summary>
    /// Demonstrates error handling in async operations
    /// </summary>
    public async Task ErrorHandlingDemo()
    {
        Console.WriteLine("4. Error Handling Demo");
        
        // Single task exception
        Console.WriteLine("   Single task exception:");
        try
        {
            await OperationThatThrowsAsync();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"   Caught: {ex.Message}");
        }
        
        // Multiple task exceptions
        Console.WriteLine("\n   Multiple tasks with exceptions:");
        try
        {
            var tasks = new[]
            {
                OperationThatThrowsAsync(),
                OperationThatThrowsAsync(),
                Task.Delay(100)
            };
            await Task.WhenAll(tasks);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"   First exception: {ex.Message}");
        }
        
        // Handling all exceptions with WhenAll
        Console.WriteLine("\n   Handling all exceptions:");
        var allTasks = new[]
        {
            SafeOperationAsync("Task 1"),
            OperationThatThrowsAsync(),
            SafeOperationAsync("Task 3")
        };
        
        var whenAllTask = Task.WhenAll(allTasks);
        try
        {
            await whenAllTask;
        }
        catch
        {
            // WhenAll aggregates all exceptions
            if (whenAllTask.Exception != null)
            {
                foreach (var ex in whenAllTask.Exception.InnerExceptions)
                {
                    Console.WriteLine($"   Exception: {ex.Message}");
                }
            }
        }
        Console.WriteLine();
    }

    // Helper methods
    private async Task LongRunningOperationAsync(CancellationToken cancellationToken)
    {
        Console.WriteLine("   Starting long-running operation...");
        
        for (int i = 0; i < 10; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(500, cancellationToken);
            Console.WriteLine($"   Step {i + 1}/10 completed");
        }
        
        Console.WriteLine("   Operation completed");
    }

    private async Task ProcessWithProgressAsync(IProgress<int> progress)
    {
        for (int i = 0; i <= 100; i += 10)
        {
            await Task.Delay(200);
            progress?.Report(i);
        }
    }

    private async Task<T> ExecuteWithTimeoutAsync<T>(Task<T> task, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource();
        var delayTask = Task.Delay(timeout, cts.Token);
        var completedTask = await Task.WhenAny(task, delayTask);
        
        if (completedTask == delayTask)
        {
            throw new TimeoutException("Operation timed out");
        }
        
        cts.Cancel(); // Cancel the delay task
        return await task;
    }

    private async Task<string> SlowOperationAsync()
    {
        await Task.Delay(1000);
        return "Completed";
    }

    private async Task OperationThatThrowsAsync()
    {
        await Task.Delay(50);
        throw new InvalidOperationException("Simulated error in async operation");
    }

    private async Task<string> SafeOperationAsync(string name)
    {
        await Task.Delay(50);
        return $"{name} completed";
    }
}
