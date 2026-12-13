// Session 12 · Demo 3 · Common pagination, filtering and sorting mistakes: /api/wrong/… ❌ next to /api/right/… ✅  (notes §13)
// Run: dotnet run --project Session12.CommonMistakes   then send the requests in Session12.CommonMistakes.http
using Session12.CommonMistakes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddSingleton<TaskService>();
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
