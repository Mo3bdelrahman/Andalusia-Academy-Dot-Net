// Session 10 · Demo 1 · Error responses: bad vs good, the ProblemDetails shape  (notes §3, §4)
// Run: dotnet run --project Session10.ErrorResponses   then send the requests in Session10.ErrorResponses.http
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
