// Session 09 · Demo 3 · Status codes: one endpoint per code  (notes §5)
// Run: dotnet run --project Session09.StatusCodes   then send the requests in Session09.StatusCodes.http
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
