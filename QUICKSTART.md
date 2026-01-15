# Quick Start Guide 🚀

## Running the Application

### Option 1: Using dotnet CLI
```bash
cd D:\src\AsuncDemo
dotnet run --project AsyncPatternDemo
```

### Option 2: Using Visual Studio
1. Open `AsyncPatternDemo.sln` in Visual Studio
2. Press F5 or click "Start"

### Option 3: Running the executable directly
```bash
cd D:\src\AsyncDemo\AsyncPatternDemo\bin\Debug\net10.0
.\AsyncPatternDemo.exe
```

## First Time User Guide

When you run the application, you'll see an interactive menu:

```
┌─────────────────────────────────────────────────────┐
│                    MAIN MENU                        │
├─────────────────────────────────────────────────────┤
│  1. Basic Async Patterns                            │
│  2. Parallel Async Patterns                         │
│  3. Advanced Async Patterns                         │
│  4. Common Anti-Patterns (What NOT to do)           │
│  5. Run All Demos                                   │
│  6. Best Practices Summary                          │
│  7. Learning Resources                              │
│  0. Exit                                            │
└─────────────────────────────────────────────────────┘
```

### Recommended Learning Path

**For Beginners:**
1. Start with option `1` (Basic Async Patterns)
2. Then try option `2` (Parallel Async Patterns)
3. Review option `6` (Best Practices Summary)
4. Check option `4` (Anti-Patterns) to see what to avoid

**For Intermediate:**
1. Jump to option `3` (Advanced Async Patterns)
2. Review option `4` (Anti-Patterns)
3. Use option `5` to see everything in sequence

**For Quick Reference:**
- Option `6` shows a comprehensive best practices guide
- Option `7` links to external learning resources

## What Each Demo Shows

### 1. Basic Async Patterns
- **Simple async/await**: How to write asynchronous methods
- **Task operations**: Task.Run, Task.Delay, Task completion
- **ValueTask**: Performance optimization for hot paths
- **Return values**: How async methods return data

**Runtime:** ~2 seconds

### 2. Parallel Async Patterns
- **Task.WhenAll**: Run multiple operations concurrently (3x faster than sequential!)
- **Task.WhenAny**: Race operations, use the fastest result
- **Parallel processing**: Process collections concurrently
- **Throttling**: Limit concurrent operations with SemaphoreSlim

**Runtime:** ~5-6 seconds

### 3. Advanced Async Patterns
- **Cancellation**: Stop long-running operations gracefully
- **Progress reporting**: Track operation progress
- **Timeouts**: Prevent operations from hanging indefinitely
- **Error handling**: Handle exceptions in async code properly

**Runtime:** ~5 seconds

### 4. Anti-Patterns (What NOT to do)
- **async void**: Why it's dangerous and what to use instead
- **Blocking**: Why .Result and .Wait() cause problems
- **Fire-and-forget**: How untracked async operations lose exceptions
- **Sync-over-async**: Performance problems from wrapping unnecessarily

**Runtime:** ~4 seconds

## Code Navigation

Want to see how something works? Open these files:

- `Program.cs` - Main menu and application flow
- `Patterns/BasicAsyncPatterns.cs` - Fundamental patterns
- `Patterns/ParallelAsyncPatterns.cs` - Concurrent execution
- `Patterns/AdvancedAsyncPatterns.cs` - Cancellation, progress, timeouts
- `AntiPatterns/CommonAsyncMistakes.cs` - What NOT to do

## Modifying and Experimenting

Feel free to:
1. **Change delay times** to see how performance changes
2. **Add breakpoints** to step through async code
3. **Modify the demos** to test your understanding
4. **Add new patterns** you want to learn

## Tips

- 💡 Pay attention to execution times - they demonstrate why async matters
- 💡 Read the console output carefully - it explains what's happening
- 💡 Try running demos multiple times to see consistent behavior
- 💡 Use option 6 as a quick reference card for best practices

## Troubleshooting

**Application won't run?**
- Ensure you have .NET 6.0 or higher installed
- Run `dotnet --version` to check

**Build errors?**
- Run `dotnet restore` first
- Then `dotnet build`

**Want to reset?**
- Simply restart the application

## Next Steps

After exploring the demos:
1. Review the code in each demo file
2. Try implementing async patterns in your own projects
3. Check out the learning resources (option 7 in the menu)
4. Read Stephen Cleary's blog for deep dives

---

**Happy Learning!** 🎓
