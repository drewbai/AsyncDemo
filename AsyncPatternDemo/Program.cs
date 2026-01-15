using System;
using System.Threading.Tasks;
using AsyncPatternDemo.Patterns;
using AsyncPatternDemo.AntiPatterns;

namespace AsyncPatternDemo;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("╔═══════════════════════════════════════════════════════╗");
        Console.WriteLine("║   ASYNC/AWAIT PATTERN DEMO & LEARNING TOOL            ║");
        Console.WriteLine("║   Learn C# async patterns through examples            ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
        
        bool exit = false;
        
        while (!exit)
        {
            DisplayMenu();
            var choice = Console.ReadLine()?.Trim();
            
            Console.Clear();
            
            try
            {
                switch (choice)
                {
                    case "1":
                        await RunBasicPatternsAsync();
                        break;
                    case "2":
                        await RunParallelPatternsAsync();
                        break;
                    case "3":
                        await RunAdvancedPatternsAsync();
                        break;
                    case "4":
                        await RunAntiPatternsAsync();
                        break;
                    case "5":
                        await RunAllDemosAsync();
                        break;
                    case "6":
                        DisplayBestPractices();
                        break;
                    case "7":
                        DisplayResources();
                        break;
                    case "0":
                    case "exit":
                    case "quit":
                        exit = true;
                        Console.WriteLine("\nThank you for using Async Pattern Demo! Happy coding! 🚀\n");
                        break;
                    default:
                        Console.WriteLine("\n❌ Invalid option. Please try again.\n");
                        break;
                }
                
                if (!exit && choice != "6" && choice != "7")
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ An error occurred: {ex.Message}");
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n┌─────────────────────────────────────────────────────┐");
        Console.WriteLine("│                    MAIN MENU                        │");
        Console.WriteLine("├─────────────────────────────────────────────────────┤");
        Console.WriteLine("│  1. Basic Async Patterns                            │");
        Console.WriteLine("│     • Simple async/await                            │");
        Console.WriteLine("│     • Task-based operations                         │");
        Console.WriteLine("│     • ValueTask optimization                        │");
        Console.WriteLine("│                                                     │");
        Console.WriteLine("│  2. Parallel Async Patterns                         │");
        Console.WriteLine("│     • Task.WhenAll (concurrent execution)           │");
        Console.WriteLine("│     • Task.WhenAny (racing operations)              │");
        Console.WriteLine("│     • Parallel foreach async                        │");
        Console.WriteLine("│     • Concurrency limiting                          │");
        Console.WriteLine("│                                                     │");
        Console.WriteLine("│  3. Advanced Async Patterns                         │");
        Console.WriteLine("│     • Cancellation tokens                           │");
        Console.WriteLine("│     • Progress reporting                            │");
        Console.WriteLine("│     • Timeout patterns                              │");
        Console.WriteLine("│     • Error handling                                │");
        Console.WriteLine("│                                                     │");
        Console.WriteLine("│  4. Common Anti-Patterns (What NOT to do)           │");
        Console.WriteLine("│     • async void problems                           │");
        Console.WriteLine("│     • Blocking on async code                        │");
        Console.WriteLine("│     • Fire-and-forget issues                        │");
        Console.WriteLine("│     • Sync-over-async problems                      │");
        Console.WriteLine("│                                                     │");
        Console.WriteLine("│  5. Run All Demos                                   │");
        Console.WriteLine("│  6. Best Practices Summary                          │");
        Console.WriteLine("│  7. Learning Resources                              │");
        Console.WriteLine("│  0. Exit                                            │");
        Console.WriteLine("└─────────────────────────────────────────────────────┘");
        Console.Write("\nSelect an option: ");
    }

    static async Task RunBasicPatternsAsync()
    {
        var demo = new BasicAsyncPatterns();
        await demo.RunAllDemosAsync();
    }

    static async Task RunParallelPatternsAsync()
    {
        var demo = new ParallelAsyncPatterns();
        await demo.RunAllDemosAsync();
    }

    static async Task RunAdvancedPatternsAsync()
    {
        var demo = new AdvancedAsyncPatterns();
        await demo.RunAllDemosAsync();
    }

    static async Task RunAntiPatternsAsync()
    {
        var demo = new CommonAsyncMistakes();
        await demo.RunAllDemosAsync();
    }

    static async Task RunAllDemosAsync()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════╗");
        Console.WriteLine("║           RUNNING ALL DEMOS                          ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════╝");
        
        await RunBasicPatternsAsync();
        await RunParallelPatternsAsync();
        await RunAdvancedPatternsAsync();
        await RunAntiPatternsAsync();
        
        Console.WriteLine("\n✅ All demos completed!");
    }

    static void DisplayBestPractices()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════╗");
        Console.WriteLine("║          ASYNC/AWAIT BEST PRACTICES                  ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");
        
        Console.WriteLine("✅ DO:");
        Console.WriteLine("  • Use async Task (not async void) for all methods except event handlers");
        Console.WriteLine("  • Use await instead of .Result or .Wait()");
        Console.WriteLine("  • Use ConfigureAwait(false) in library code");
        Console.WriteLine("  • Use Task.WhenAll for parallel operations");
        Console.WriteLine("  • Use CancellationToken for long-running operations");
        Console.WriteLine("  • Use ValueTask for hot paths with frequent synchronous completion");
        Console.WriteLine("  • Return Task directly when you don't need to await (return vs await)");
        Console.WriteLine("  • Use IAsyncEnumerable for streaming data");
        Console.WriteLine("  • Handle exceptions properly with try-catch");
        Console.WriteLine("  • Use SemaphoreSlim for throttling concurrent operations\n");
        
        Console.WriteLine("❌ DON'T:");
        Console.WriteLine("  • Don't use async void (except event handlers)");
        Console.WriteLine("  • Don't block on async code with .Result or .Wait()");
        Console.WriteLine("  • Don't use Task.Run for I/O-bound operations");
        Console.WriteLine("  • Don't ignore Task results (fire-and-forget without error handling)");
        Console.WriteLine("  • Don't mix blocking and async code");
        Console.WriteLine("  • Don't create sync wrappers over async methods");
        Console.WriteLine("  • Don't use Thread.Sleep in async methods (use Task.Delay)");
        Console.WriteLine("  • Don't assume execution order without proper synchronization\n");
        
        Console.WriteLine("💡 PERFORMANCE TIPS:");
        Console.WriteLine("  • Avoid unnecessary async/await (return Task directly when possible)");
        Console.WriteLine("  • Use ValueTask to reduce allocations in hot paths");
        Console.WriteLine("  • Batch operations with Task.WhenAll");
        Console.WriteLine("  • Use async streams (IAsyncEnumerable) for large datasets");
        Console.WriteLine("  • Consider pooling for frequently allocated objects\n");
        
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }

    static void DisplayResources()
    {
        Console.WriteLine("\n╔═══════════════════════════════════════════════════════╗");
        Console.WriteLine("║            LEARNING RESOURCES                        ║");
        Console.WriteLine("╚═══════════════════════════════════════════════════════╝\n");
        
        Console.WriteLine("📚 OFFICIAL DOCUMENTATION:");
        Console.WriteLine("  • Microsoft Docs: Async/Await");
        Console.WriteLine("    https://docs.microsoft.com/en-us/dotnet/csharp/async");
        Console.WriteLine("  • Task-based Asynchronous Pattern (TAP)");
        Console.WriteLine("    https://docs.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/task-based-asynchronous-pattern-tap\n");
        
        Console.WriteLine("📖 RECOMMENDED READING:");
        Console.WriteLine("  • Stephen Cleary's Blog");
        Console.WriteLine("    https://blog.stephencleary.com/");
        Console.WriteLine("  • \"Async/Await Best Practices\" by Stephen Cleary");
        Console.WriteLine("  • \"Concurrency in C# Cookbook\" by Stephen Cleary\n");
        
        Console.WriteLine("🎓 KEY CONCEPTS TO MASTER:");
        Console.WriteLine("  1. Difference between asynchrony and parallelism");
        Console.WriteLine("  2. How async/await works (state machines)");
        Console.WriteLine("  3. SynchronizationContext and ConfigureAwait");
        Console.WriteLine("  4. ValueTask vs Task");
        Console.WriteLine("  5. IAsyncEnumerable and async streams");
        Console.WriteLine("  6. Cancellation and cooperative cancellation");
        Console.WriteLine("  7. Proper exception handling in async code\n");
        
        Console.WriteLine("🔧 TOOLS:");
        Console.WriteLine("  • AsyncFixer (Roslyn analyzer for async issues)");
        Console.WriteLine("  • Visual Studio async debugging tools");
        Console.WriteLine("  • BenchmarkDotNet (for performance testing)\n");
        
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();
        Console.Clear();
    }
}
