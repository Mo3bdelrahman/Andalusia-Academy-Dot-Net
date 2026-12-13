// Session 10 · Demo 4 · Validation errors: the automatic 400 and a custom response factory  (notes §8)
// Run: dotnet run --project Session10.ValidationErrors   then send the requests in Session10.ValidationErrors.http
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// ===== 8.2 A custom InvalidModelStateResponseFactory (notes §8.2) =====
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            // The deck's version, kept so you can compare: only for /api/deck-style/… (notes §8.2).
            if (context.HttpContext.Request.Path.StartsWithSegments("/api/deck-style"))
            {
                var errors = context.ModelState
                    .Where(e => e.Value?.Errors.Count > 0)
                    .ToDictionary(
                        k => k.Key,
                        v => v.Value!.Errors.Select(e => e.ErrorMessage).ToArray());
                var deckProblem = new ValidationProblemDetails(errors)
                {
                    Status = 400,
                    Title = "One or more validation errors occurred.",
                };
                return new BadRequestObjectResult(deckProblem);
            }

            // ✅ Better: let ASP.NET Core build it, so you keep "type", "traceId" and the 8.3 customisation.
            var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
            ValidationProblemDetails problem = factory.CreateValidationProblemDetails(
                context.HttpContext, context.ModelState, statusCode: StatusCodes.Status400BadRequest);
            return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        };
    });
// ===== 8.3 🆕 Add fields to EVERY ProblemDetails in one place (notes §8.3) =====
// Runs for the automatic 400, ValidationProblem(), Problem(), NotFound()…
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = ctx =>
    {
        ctx.ProblemDetails.Instance ??= ctx.HttpContext.Request.Path;
        if (ctx.ProblemDetails is HttpValidationProblemDetails)
        {
            ctx.ProblemDetails.Extensions["errorCode"] = "VALIDATION_FAILED";
        }
    };
});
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
