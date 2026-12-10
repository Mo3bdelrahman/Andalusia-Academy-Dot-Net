// Session 08 · Demo 4 · Common Mistakes  (notes §9)
// Run: dotnet run --project Session08.CommonMistakes
// Each mistake: ❌ wrong, then ✅ right. Mistakes that need a running web app are shown as comments
// with the exact error we saw. Small types are at the bottom of the file.

using Microsoft.Extensions.DependencyInjection;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ in the Windows console

Console.WriteLine("=== Session 08 · Common Mistakes ===\n");

// ----- 1. Forgetting to register a service -----
Console.WriteLine("1. A controller needs a service that was never registered");
var missing = new ServiceCollection();
missing.AddScoped<TasksController>();                      // ITaskService is NOT registered
try
{
    using var sp = missing.BuildServiceProvider();
    sp.CreateScope().ServiceProvider.GetRequiredService<TasksController>();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   ❌ {ex.Message}");
}
Console.WriteLine("   ✅ builder.Services.AddScoped<ITaskService, TaskService>();");
Console.WriteLine();

// ----- 2. Asking for the class when you registered the interface -----
Console.WriteLine("2. Constructor asks for TaskService, but ITaskService was registered");
var concrete = new ServiceCollection();
concrete.AddScoped<ITaskService, TaskService>();
concrete.AddScoped<ConcreteController>();                  // its constructor wants TaskService
try
{
    using var sp = concrete.BuildServiceProvider();
    sp.CreateScope().ServiceProvider.GetRequiredService<ConcreteController>();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   ❌ {ex.Message}");
}
Console.WriteLine("   ✅ depend on the interface: public TasksController(ITaskService taskService)");
Console.WriteLine();

// ----- 3. Non-static list in a Scoped repository -----
Console.WriteLine("3. Storing data in a normal field of a Scoped repository");
var scoped = new ServiceCollection();
scoped.AddScoped<ForgetfulRepository>();
scoped.AddScoped<StaticListRepository>();
using (var sp = scoped.BuildServiceProvider())
{
    using (var request1 = sp.CreateScope())                // POST in request 1
    {
        request1.ServiceProvider.GetRequiredService<ForgetfulRepository>().Add("Buy milk");
        request1.ServiceProvider.GetRequiredService<StaticListRepository>().Add("Buy milk");
    }
    using var request2 = sp.CreateScope();                 // GET in request 2
    Console.WriteLine($"   ❌ field list:  request 2 sees {request2.ServiceProvider.GetRequiredService<ForgetfulRepository>().Count} task(s)   (a new repository, a new empty list)");
    Console.WriteLine($"   ✅ static list: request 2 sees {request2.ServiceProvider.GetRequiredService<StaticListRepository>().Count} task(s)   (until Session 14's database)");
}
Console.WriteLine();

// ----- 4. Captive dependency: Scoped inside a Singleton -----
Console.WriteLine("4. Injecting a Scoped service into a Singleton");
var captive = new ServiceCollection();
captive.AddScoped<ITaskService, TaskService>();
captive.AddSingleton<TaskCache>();                         // TaskCache needs ITaskService
try
{
    captive.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
}
catch (AggregateException ex)
{
    Console.WriteLine($"   ❌ Development: the app won't start → {ex.InnerException?.InnerException?.Message}");
}
Console.WriteLine("   ❌ Production: no error at all; the Scoped service silently lives forever");
Console.WriteLine("   ✅ make TaskCache Scoped too, or make the dependency a Singleton");
Console.WriteLine();

// ----- 5. Registering after Build() -----
Console.WriteLine("5. Adding a service after builder.Build()");
var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder();
var app = builder.Build();
try
{
    builder.Services.AddScoped<ITaskService, TaskService>();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"   ❌ {ex.Message}");
}
Console.WriteLine("   ✅ every builder.Services.Add…() line goes ABOVE var app = builder.Build();");
Console.WriteLine();

// ----- 6. Mistakes you only see in a running Web API (we ran each one) -----
Console.WriteLine("6. Seen only when the Web API runs:");
// a) Forgetting app.MapControllers();
//    → every /api/... URL returns 404 Not Found. No error, no warning.
Console.WriteLine("   ❌ no app.MapControllers()              → every request: 404 Not Found");
// b) [ApiController] without a [Route] attribute
//    → Unhandled exception. System.InvalidOperationException: Action 'NoRouteController.Get' does not have
//      an attribute route. Action methods on controllers annotated with ApiControllerAttribute must be attribute routed.
Console.WriteLine("   ❌ [ApiController] without [Route(...)]  → the app crashes at startup");
// c) CreatedAtAction(nameof(GetByIdAsync), ...) when the action is called GetByIdAsync
//    → 500: System.InvalidOperationException: No route matches the supplied values.
//      (.NET removes "Async" from action names, so "GetByIdAsync" is not found. The item IS saved anyway!)
Console.WriteLine("   ❌ CreatedAtAction(nameof(GetByIdAsync)) → 500 \"No route matches the supplied values.\"");
Console.WriteLine("   ✅ app.MapControllers(); [Route(\"api/[controller]\")]; name actions GetById, or use ActionName");

Console.WriteLine("\nDone. Next: the lab notes in ../Lab");

// ---------- small types used above ----------
interface ITaskService { int Count(); }
class TaskService : ITaskService { public int Count() => 0; }

class TasksController(ITaskService taskService)
{
    public int Count() => taskService.Count();
}

class ConcreteController(TaskService taskService)          // ❌ asks for the class
{
    public int Count() => taskService.Count();
}

class TaskCache(ITaskService taskService)                  // registered as Singleton
{
    public int Count() => taskService.Count();
}

class ForgetfulRepository
{
    private readonly List<string> _tasks = [];             // ❌ new list for every new repository
    public void Add(string title) => _tasks.Add(title);
    public int Count => _tasks.Count;
}

class StaticListRepository
{
    private static readonly List<string> _tasks = [];      // ✅ one list shared by every request
    public void Add(string title) => _tasks.Add(title);
    public int Count => _tasks.Count;
}
