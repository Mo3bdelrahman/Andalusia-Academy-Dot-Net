// Session 09 · Demo 4 · Common Mistakes: wrong status codes next to the right ones  (notes §6, §9)
// Run: dotnet run --project Session09.CommonMistakes   then send the requests in Session09.CommonMistakes.http
// /api/wrong/... = ❌ what real APIs get wrong     /api/right/... = ✅ the fix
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
