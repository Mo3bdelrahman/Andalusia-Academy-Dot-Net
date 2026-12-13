// Session 10 · Demo 5 · Common mistakes: /api/wrong/… ❌ next to /api/right/… ✅  (notes §10)
// Run: dotnet run --project Session10.CommonMistakes   then send the requests in Session10.CommonMistakes.http
using Session10.CommonMistakes.Middleware;
using Session10.CommonMistakes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

// ❌ Mistake 6: a middleware that runs BEFORE the exception handler. Its exceptions escape.
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api/wrong/late-handler"),
    branch => branch.Use((HttpContext _, RequestDelegate _) =>
        throw new InvalidOperationException("Thrown by a middleware registered before the handler")));

app.UseMiddleware<GlobalExceptionMiddleware>();    // ✅ the handler, as early as possible

// ✅ The same throwing middleware AFTER the handler: caught like everything else.
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api/right/late-handler"),
    branch => branch.Use((HttpContext _, RequestDelegate _) =>
        throw new InvalidOperationException("Thrown by a middleware registered after the handler")));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
