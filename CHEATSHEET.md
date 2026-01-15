# Async/Await Cheat Sheet 📋

## Quick Reference for C# Async Patterns

### Basic Syntax

```csharp
// Async method signature
public async Task<string> GetDataAsync()
{
    await Task.Delay(1000);
    return "Data";
}

// Calling async method
var result = await GetDataAsync();
```

### Task Types

| Type | Use Case | Example |
|------|----------|---------|
| `Task` | Async operation, no return value | `async Task SaveAsync()` |
| `Task<T>` | Async operation, returns T | `async Task<string> GetAsync()` |
| `ValueTask<T>` | Hot path, often synchronous | `async ValueTask<int> GetCachedAsync()` |
| `void` | ⚠️ **Event handlers ONLY** | `async void Button_Click(...)` |

### Common Patterns

#### 1. Simple Async/Await
```csharp
public async Task<User> GetUserAsync(int id)
{
    var response = await httpClient.GetAsync($"/api/users/{id}");
    return await response.Content.ReadFromJsonAsync<User>();
}
```

#### 2. Parallel Execution (Task.WhenAll)
```csharp
// Run multiple operations concurrently
var task1 = GetUserAsync(1);
var task2 = GetOrdersAsync(1);
var task3 = GetProductsAsync();

await Task.WhenAll(task1, task2, task3);

var user = task1.Result;
var orders = task2.Result;
var products = task3.Result;
```

#### 3. First to Complete (Task.WhenAny)
```csharp
var tasks = servers.Select(s => s.FetchDataAsync());
var completed = await Task.WhenAny(tasks);
var result = await completed;
```

#### 4. Cancellation
```csharp
public async Task ProcessAsync(CancellationToken cancellationToken)
{
    for (int i = 0; i < 1000; i++)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await ProcessItemAsync(i, cancellationToken);
    }
}

// Usage
var cts = new CancellationTokenSource();
cts.CancelAfter(TimeSpan.FromSeconds(30));
await ProcessAsync(cts.Token);
```

#### 5. Timeout
```csharp
public async Task<T> WithTimeout<T>(Task<T> task, TimeSpan timeout)
{
    using var cts = new CancellationTokenSource();
    var delayTask = Task.Delay(timeout, cts.Token);
    
    if (await Task.WhenAny(task, delayTask) == delayTask)
        throw new TimeoutException();
    
    cts.Cancel();
    return await task;
}
```

#### 6. Progress Reporting
```csharp
public async Task ProcessAsync(IProgress<int> progress)
{
    for (int i = 0; i <= 100; i++)
    {
        await Task.Delay(100);
        progress?.Report(i);
    }
}

// Usage
var progress = new Progress<int>(p => Console.WriteLine($"{p}%"));
await ProcessAsync(progress);
```

#### 7. Concurrency Limiting
```csharp
private readonly SemaphoreSlim _semaphore = new(3); // Max 3 concurrent

public async Task ProcessItemAsync(int item)
{
    await _semaphore.WaitAsync();
    try
    {
        await DoWorkAsync(item);
    }
    finally
    {
        _semaphore.Release();
    }
}
```

#### 8. Retry Pattern
```csharp
public async Task<T> RetryAsync<T>(
    Func<Task<T>> operation, 
    int maxRetries = 3)
{
    for (int i = 0; i < maxRetries; i++)
    {
        try
        {
            return await operation();
        }
        catch (Exception) when (i < maxRetries - 1)
        {
            await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, i)));
        }
    }
    throw new Exception("Max retries exceeded");
}
```

### ✅ DO's

```csharp
// ✅ Use async Task
public async Task ProcessAsync() { }

// ✅ Await async calls
var result = await GetDataAsync();

// ✅ ConfigureAwait(false) in libraries
await Task.Delay(1000).ConfigureAwait(false);

// ✅ Return Task directly (no await needed)
public Task<string> GetAsync() 
    => httpClient.GetStringAsync(url);

// ✅ Use CancellationToken
public async Task DoWork(CancellationToken ct) 
    => await Task.Delay(1000, ct);

// ✅ Parallel with Task.WhenAll
await Task.WhenAll(task1, task2, task3);

// ✅ Use Task.Delay (not Thread.Sleep)
await Task.Delay(1000);
```

### ❌ DON'Ts

```csharp
// ❌ NEVER async void (except event handlers)
public async void ProcessAsync() { } // BAD!

// ❌ NEVER block with .Result or .Wait()
var result = GetDataAsync().Result; // DEADLOCK RISK!

// ❌ NEVER use Thread.Sleep in async
Thread.Sleep(1000); // Use Task.Delay instead!

// ❌ NEVER ignore async without handling
_ = ProcessAsync(); // Lost exceptions!

// ❌ NEVER use Task.Run for I/O
await Task.Run(async () => await GetDataAsync()); // Wasteful!

// ❌ NEVER create sync wrapper
public string GetData() 
    => GetDataAsync().Result; // BAD!
```

## Exception Handling

### Single Task
```csharp
try
{
    await OperationAsync();
}
catch (Exception ex)
{
    // Handle exception
}
```

### Multiple Tasks (Task.WhenAll)
```csharp
var tasks = new[] { Task1(), Task2(), Task3() };
var whenAll = Task.WhenAll(tasks);

try
{
    await whenAll;
}
catch
{
    // Only first exception is caught here
    // To get all exceptions:
    foreach (var ex in whenAll.Exception.InnerExceptions)
    {
        // Handle each exception
    }
}
```

## Performance Tips

1. **Avoid unnecessary async/await**
   ```csharp
   // Bad
   public async Task<string> GetAsync()
       => await httpClient.GetStringAsync(url);
   
   // Good (no state machine overhead)
   public Task<string> GetAsync()
       => httpClient.GetStringAsync(url);
   ```

2. **Use ValueTask for hot paths**
   ```csharp
   // When operation often completes synchronously
   public ValueTask<string> GetCachedAsync(string key)
   {
       if (_cache.TryGetValue(key, out var value))
           return new ValueTask<string>(value);
       
       return new ValueTask<string>(FetchAsync(key));
   }
   ```

3. **Batch with Task.WhenAll**
   ```csharp
   // Sequential: 3000ms
   foreach (var item in items)
       await ProcessAsync(item);
   
   // Parallel: ~1000ms
   await Task.WhenAll(items.Select(ProcessAsync));
   ```

## Common Scenarios

### API Call with Timeout
```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
var response = await httpClient.GetAsync(url, cts.Token);
```

### Parallel API Calls
```csharp
var userTask = GetUserAsync(id);
var ordersTask = GetOrdersAsync(id);
var settingsTask = GetSettingsAsync(id);

await Task.WhenAll(userTask, ordersTask, settingsTask);

return new {
    User = userTask.Result,
    Orders = ordersTask.Result,
    Settings = settingsTask.Result
};
```

### Process Collection with Throttling
```csharp
var semaphore = new SemaphoreSlim(5); // Max 5 concurrent
var tasks = items.Select(async item =>
{
    await semaphore.WaitAsync();
    try { return await ProcessAsync(item); }
    finally { semaphore.Release(); }
});

var results = await Task.WhenAll(tasks);
```

## Debugging Tips

1. **Use async debugging in Visual Studio**
   - Set breakpoints in async methods
   - Use "Tasks" window to see all running tasks
   - Check "Call Stack" for async call chains

2. **Avoid losing stack traces**
   ```csharp
   // Bad - loses stack trace
   throw ex;
   
   // Good - preserves stack trace
   throw;
   ```

3. **Use meaningful task names**
   ```csharp
   var task = Task.Run(() => Process(), cancellationToken);
   task.ContinueWith(t => Log(t.Exception), 
       TaskContinuationOptions.OnlyOnFaulted);
   ```

## Resources

- **Microsoft Docs**: https://docs.microsoft.com/en-us/dotnet/csharp/async
- **Stephen Cleary's Blog**: https://blog.stephencleary.com/
- **Async/Await Best Practices**: MSDN Article by Stephen Cleary
- **This Demo Tool**: Run it to see live examples!

---

**Print this cheat sheet and keep it handy!** 📌
