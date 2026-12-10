// Session 08 · Demo 3 · Dependency injection & service lifetimes  (notes §6)
// Run: dotnet run --project Session08.DependencyInjection
// Uses the same container as ASP.NET Core. Each "scope" below plays the part of one HTTP request.

using Microsoft.Extensions.DependencyInjection;
using Session08.DependencyInjection.Layers;
using Session08.DependencyInjection.Lifetimes;

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show ✅ ❌ → in the Windows console

Console.WriteLine("=== Session 08 · Dependency Injection ===\n");

// ===== 6.1 Without DI (notes §6.1) =====
Console.WriteLine("--- 6.1 Without DI: the class calls new ---");
var tight = new TightTaskService();
Console.WriteLine($"TightTaskService.GetAll()  = {string.Join(", ", tight.GetAll())}");
Console.WriteLine("❌ can't swap TaskRepository for a fake without editing TightTaskService");
Console.WriteLine();

// ===== 6.2 With DI: register once, resolve the whole chain (notes §6.2) =====
Console.WriteLine("--- 6.2 With DI: the container builds the chain ---");
var services = new ServiceCollection();
services.AddScoped<ITaskRepository, TaskRepository>();     // interface → class
services.AddScoped<ITaskService, TaskService>();
services.AddScoped<TasksController>();                     // ASP.NET Core does this for controllers
using (ServiceProvider provider = services.BuildServiceProvider())
using (IServiceScope request = provider.CreateScope())
{
    var controller = request.ServiceProvider.GetRequiredService<TasksController>();
    Console.WriteLine($"resolved                   = {controller.Describe()}");
    Console.WriteLine($"controller.GetAll()        = {string.Join(", ", controller.GetAll())}");
}
Console.WriteLine();

// ===== 6.3 Swap the implementation: change one line, nothing else (notes §6.3) =====
Console.WriteLine("--- 6.3 Swap the repository: one registration changes ---");
var testServices = new ServiceCollection();
testServices.AddScoped<ITaskRepository, FakeTaskRepository>();   // ← the only change
testServices.AddScoped<ITaskService, TaskService>();
testServices.AddScoped<TasksController>();
using (ServiceProvider provider = testServices.BuildServiceProvider())
using (IServiceScope request = provider.CreateScope())
{
    var controller = request.ServiceProvider.GetRequiredService<TasksController>();
    Console.WriteLine($"resolved                   = {controller.Describe()}");
    Console.WriteLine($"controller.GetAll()        = {string.Join(", ", controller.GetAll())}");
}
Console.WriteLine();

// ===== 6.4 Lifetimes across two requests (notes §6.4) =====
Console.WriteLine("--- 6.4 Lifetimes: resolve each service twice per request ---");
var lifetimeServices = new ServiceCollection();
lifetimeServices.AddSingleton<SingletonClock>();
lifetimeServices.AddScoped<ScopedCart>();
lifetimeServices.AddTransient<TransientId>();
using (ServiceProvider provider = lifetimeServices.BuildServiceProvider())
{
    Console.WriteLine("            Singleton   Scoped   Transient");
    for (int r = 1; r <= 2; r++)
    {
        using IServiceScope request = provider.CreateScope();   // one HTTP request
        IServiceProvider sp = request.ServiceProvider;
        string singleton = $"{sp.GetRequiredService<SingletonClock>()} {sp.GetRequiredService<SingletonClock>()}";
        string scoped = $"{sp.GetRequiredService<ScopedCart>()} {sp.GetRequiredService<ScopedCart>()}";
        string transient = $"{sp.GetRequiredService<TransientId>()} {sp.GetRequiredService<TransientId>()}";
        Console.WriteLine($"request {r}   {singleton,-9}   {scoped,-6}   {transient}");
    }
}
Console.WriteLine();

// ===== 6.5 Captive dependency: a Singleton holding a Scoped service (notes §6.5) =====
Console.WriteLine("--- 6.5 Captive dependency ---");
var captiveServices = new ServiceCollection();
captiveServices.AddSingleton<CaptiveCache>();     // lives forever…
captiveServices.AddScoped<ScopedCart>();          // …but needs a per-request object

// a) No validation (the default outside Development): it "works", but the Scoped object is captured.
using (ServiceProvider provider = captiveServices.BuildServiceProvider())
{
    for (int r = 1; r <= 2; r++)
    {
        using IServiceScope request = provider.CreateScope();
        var cache = request.ServiceProvider.GetRequiredService<CaptiveCache>();
        Console.WriteLine($"❌ request {r}: cache {cache} holds cart {cache.Cart}   (should be a new cart per request)");
    }
}

// b) With scope validation (what ASP.NET Core turns on in Development): it fails at startup.
try
{
    captiveServices.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true, ValidateOnBuild = true });
}
catch (AggregateException ex)
{
    Console.WriteLine($"✅ validation on: {ex.InnerException?.Message}");
}
Console.WriteLine();

// ===== 6.6 Register before Build() (notes §6.6) =====
Console.WriteLine("--- 6.6 Registering after builder.Build() ---");
var builder = Microsoft.AspNetCore.Builder.WebApplication.CreateBuilder();
builder.Services.AddScoped<ITaskService, TaskService>();   // ✅ before Build()
var app = builder.Build();
try
{
    builder.Services.AddScoped<ITaskRepository, TaskRepository>();   // ❌ after Build()
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"❌ after Build(): InvalidOperationException: {ex.Message}");
}

Console.WriteLine("\nDone. Next: Session08.CommonMistakes");
