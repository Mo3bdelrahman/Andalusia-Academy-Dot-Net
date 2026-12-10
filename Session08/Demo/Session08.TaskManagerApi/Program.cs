// Session 08 · Demo 1 · TaskManagerApi: generated project + layers + DI + TasksController  (notes §3, §5, §6, §7)
// Run: dotnet run --project Session08.TaskManagerApi   then send the requests in Session08.TaskManagerApi.http
using Session08.TaskManagerApi.Repositories;
using Session08.TaskManagerApi.Repositories.Interfaces;
using Session08.TaskManagerApi.Services;
using Session08.TaskManagerApi.Services.Interfaces;

// ===== Phase 1: builder: register services (notes §3.2, §6.4) =====
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();                                    // .NET 9+: an OpenAPI document, no Swagger UI
builder.Services.AddScoped<ITaskService, TaskService>();          // one instance per HTTP request
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

var app = builder.Build();                                        // the container is sealed from here

// ===== Phase 2: pipeline: middleware in order (notes §3.2, §4) =====
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();                                             // GET /openapi/v1.json
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();                                             // URL → controller action

app.Run();                                                        // start the server, block until Ctrl+C
