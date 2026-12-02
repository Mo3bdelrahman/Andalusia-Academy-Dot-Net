// Session 07 · Demo 6 · async / await  (notes §8)
// Run: dotnet run --project Session07.AsyncAwait

using System.Diagnostics;
using Session07.AsyncAwait.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 07 · async / await ===\n");

// ===== 8.2 Task<T> and await (notes §8.2) =====
Console.WriteLine("--- 8.2 await a Task<string> ---");
string result = await FetchDataAsync();       // top-level code can use await directly
Console.WriteLine($"result                 = {result}");
Console.WriteLine();

// ===== 8.2 Start now, await later =====
Console.WriteLine("--- 8.2 The order things happen ---");
Task<string> pending = FetchDataAsync();       // starts, returns a Task right away
Console.WriteLine("1. FetchDataAsync started, not finished yet");
Console.WriteLine($"2. pending.IsCompleted  = {pending.IsCompleted}");
string later = await pending;                  // now wait for the result
Console.WriteLine($"3. awaited              = {later}");
Console.WriteLine();

// ===== 8.3 One after another vs at the same time (notes §8.3) =====
Console.WriteLine("--- 8.3 Sequential vs Task.WhenAll ---");
var watch = Stopwatch.StartNew();
await WaitAsync(300);
await WaitAsync(300);
await WaitAsync(300);
long sequential = watch.ElapsedMilliseconds;

watch.Restart();
await Task.WhenAll(WaitAsync(300), WaitAsync(300), WaitAsync(300));
long together = watch.ElapsedMilliseconds;
Console.WriteLine($"3 waits one by one     ≈ 900 ms   (at least 900: {sequential >= 900})");
Console.WriteLine($"3 waits with WhenAll   ≈ 300 ms   (faster: {together < sequential})");
Console.WriteLine();

// ===== 8.4 Exceptions (notes §8.4) =====
Console.WriteLine("--- 8.4 Exceptions from an async Task ---");
try
{
    await FailAsync();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"caught with await      = ✅ {ex.Message}");
}
// async void FailVoid() { ... } → the caller CAN'T catch its exception; it crashes the app.
Console.WriteLine();

// ===== 8.5 Service call, like a controller action (notes §8.5) =====
Console.WriteLine("--- 8.5 Like a Web API action ---");
var service = new TaskService();
foreach (int id in new[] { 1, 99 })
{
    TaskItem? task = await service.GetByIdAsync(id);
    string response = task is null ? "404 NotFound" : $"200 Ok → {task.Title}";
    Console.WriteLine($"GET /tasks/{id,-3}          = {response}");
}

Console.WriteLine("\nDone. Next: Session07.CommonMistakes");

// The deck's example: Task.Delay stands in for slow I/O (database, HTTP...).
static async Task<string> FetchDataAsync()
{
    await Task.Delay(500);
    return "Data loaded";
}

static async Task WaitAsync(int ms) => await Task.Delay(ms);

static async Task FailAsync()
{
    await Task.Delay(50);
    throw new InvalidOperationException("database unavailable");
}
