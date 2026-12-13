// Session 12 · Demo 2 · Filtering & sorting: TaskFilterParams, a sort whitelist, everything composed  (notes §11)
// Run: dotnet run --project Session12.FilteringSorting   then send the requests in Session12.FilteringSorting.http
using Session12.FilteringSorting.Services;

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
