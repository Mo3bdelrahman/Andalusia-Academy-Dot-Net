// Session 08 · Demo 2 · Middleware pipeline  (notes §4)
// Run: dotnet run --project Session08.Middleware   then send the requests in Session08.Middleware.http
// Watch THIS console window: every middleware prints a line on the way in (→) and on the way out (←).

Console.OutputEncoding = System.Text.Encoding.UTF8;   // show → ← ✅ ❌ in the Windows console

var builder = WebApplication.CreateBuilder(args);
builder.Logging.ClearProviders();                     // keep the console clean: only our own lines
var app = builder.Build();

// ===== 4.2 Each middleware: work before next(), call next(), work after next() (notes §4.2) =====
app.Use(async (context, next) =>
{
    Console.WriteLine($"\n=== {context.Request.Method} {context.Request.Path} ===");
    Console.WriteLine("→ 1 Logger     in");
    await next(context);                              // hand over to middleware 2
    Console.WriteLine($"← 1 Logger     out  status {context.Response.StatusCode}");
});

app.Use(async (context, next) =>
{
    var watch = System.Diagnostics.Stopwatch.StartNew();
    Console.WriteLine("→ 2 Timer      in");
    await next(context);
    Console.WriteLine($"← 2 Timer      out  (took {watch.ElapsedMilliseconds} ms)");
});

// ===== 4.3 Short-circuit: answer early, never call next() (notes §4.3) =====
app.Use(async (context, next) =>
{
    Console.WriteLine("→ 3 ApiKey     in");
    if (context.Request.Path.StartsWithSegments("/admin")
        && context.Request.Headers["X-Api-Key"] != "secret")
    {
        Console.WriteLine("  ❌ 3 ApiKey   no key → 401, short-circuit (endpoint never runs)");
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsync("No API key.");
        return;                                       // next() is NOT called
    }
    await next(context);
    Console.WriteLine("← 3 ApiKey     out");
});

// ===== 4.4 Map: a branch for one path; Run: a terminal middleware (notes §4.4) =====
app.Map("/health", branch =>
{
    branch.Run(async context =>                       // Run never calls next(): the branch ends here
    {
        Console.WriteLine("  ✅ /health    terminal middleware answers");
        await context.Response.WriteAsync("Healthy");
    });
});

// ===== Endpoints: the end of the pipeline (notes §4.2) =====
app.MapGet("/tasks", () =>
{
    Console.WriteLine("  ✅ endpoint   GET /tasks runs");
    return Results.Ok(new[] { "Learn middleware", "Build the API" });
});

app.MapGet("/admin", () =>
{
    Console.WriteLine("  ✅ endpoint   GET /admin runs");
    return Results.Ok("Welcome, admin");
});

app.Run();
