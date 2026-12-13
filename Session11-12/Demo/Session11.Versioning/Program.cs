// Session 11 · Demo 1 · API versioning with Asp.Versioning: v1 and v2 side by side, deprecation, sunset  (notes §3–§6)
// Run: dotnet run --project Session11.Versioning   then send the requests in Session11.Versioning.http
using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();            // version errors come back as ProblemDetails (Session 10)

// ===== 5.2 Configure versioning (notes §5.2) =====
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.ReportApiVersions = true;            // api-supported-versions / api-deprecated-versions headers

    // ===== 4 The three strategies (notes §4) =====
    // The URL segment for /api/v1/users, a query string or a header for /api/products.
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new QueryStringApiVersionReader("api-version"),
        new HeaderApiVersionReader("Api-Version"));

    // ===== 6.2 Deprecation + sunset policies (notes §6.2) =====
    // "Users" = the API name: UsersV1Controller and UsersV2Controller both count as "Users".
    options.Policies.Deprecate("Users", 1.0)
        .Effective(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero))
        .Link("https://example.com/docs/v1-deprecation");
    options.Policies.Sunset("Users", 1.0)
        .Effective(new DateTimeOffset(2027, 1, 1, 0, 0, 0, TimeSpan.Zero))
        .Link("https://example.com/docs/migrate-to-v2");
})
.AddMvc()                                        // version controllers (analyzer AV0013 asks for it)
.AddApiExplorer(options =>                       // describes each version for OpenAPI / Swagger (Session 13)
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();                        // a 404 for /api/v3/… gets a ProblemDetails body

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
