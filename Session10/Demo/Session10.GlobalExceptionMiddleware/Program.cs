// Session 10 · Demo 2 · Global exception middleware + domain exceptions from the service layer  (notes §5, §6)
// Run: dotnet run --project Session10.GlobalExceptionMiddleware   then send the requests in Session10.GlobalExceptionMiddleware.http
using Session10.GlobalExceptionMiddleware.Middleware;
using Session10.GlobalExceptionMiddleware.Repositories;
using Session10.GlobalExceptionMiddleware.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

var app = builder.Build();

// ===== 5.4 Registration order (notes §5.4) =====
// FIRST in the pipeline: it wraps everything after it, so it sees every exception.
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
