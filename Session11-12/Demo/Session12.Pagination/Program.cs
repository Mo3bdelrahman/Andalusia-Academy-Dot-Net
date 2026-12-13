// Session 12 · Demo 1 · Offset pagination: PaginationParams, PagedResult<T>, the instability problem, cursor pagination  (notes §8–§10)
// Run: dotnet run --project Session12.Pagination   then send the requests in Session12.Pagination.http
using Session12.Pagination.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<TaskService>();     // one in-memory list for the whole app
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
