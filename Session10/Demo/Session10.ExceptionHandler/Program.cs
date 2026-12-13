// Session 10 · Demo 3 · 🆕 The built-in way: AddProblemDetails + IExceptionHandler + UseExceptionHandler  (notes §7)
// Run: dotnet run --project Session10.ExceptionHandler   then send the requests in Session10.ExceptionHandler.http
using Session10.ExceptionHandler.Handlers;
using Session10.ExceptionHandler.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSingleton<ITaskService, TaskService>();

// ===== 7.1 Register the services (notes §7.1) =====
builder.Services.AddProblemDetails(options =>
{
    // Runs for EVERY ProblemDetails the app writes: add "instance" everywhere.
    options.CustomizeProblemDetails = ctx =>
        ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path;
});
builder.Services.AddExceptionHandler<DomainExceptionHandler>();   // our handler, tried first

var app = builder.Build();

// ===== 7.3 The pipeline (notes §7.3) =====
app.UseExceptionHandler();       // FIRST: catches exceptions, asks the IExceptionHandlers, else a generic 500
app.UseStatusCodePages();        // empty 4xx/5xx responses (e.g. an unknown URL) get a ProblemDetails body too

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
