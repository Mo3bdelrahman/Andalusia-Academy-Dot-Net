// Session 09 · Demo 1 · HTTP methods: GET, POST, PUT, PATCH, DELETE on one resource  (notes §3)
// Run: dotnet run --project Session09.HttpMethods   then send the requests in Session09.HttpMethods.http, top to bottom
using Session09.HttpMethods.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
