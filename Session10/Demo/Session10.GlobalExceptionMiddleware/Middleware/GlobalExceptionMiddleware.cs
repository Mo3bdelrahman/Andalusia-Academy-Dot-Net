using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Session10.GlobalExceptionMiddleware.Exceptions;

namespace Session10.GlobalExceptionMiddleware.Middleware;

// ===== 5.2 The middleware class (notes §5.2, §5.3) =====
// The deck's middleware, with the fixes from the notes: problem+json, type, instance and traceId.
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);                       // run the rest of the pipeline
        }
        catch (Exception ex) when (context.Response.HasStarted)
        {
            // Too late to change the status code: log it and let the server abort the response.
            _logger.LogError(ex, "Exception after the response started");
            throw;
        }
        catch (NotFoundException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status404NotFound, "Resource not found", ex.Message);
        }
        catch (ForbiddenException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status403Forbidden, "Forbidden", ex.Message);
        }
        catch (ConflictException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status409Conflict, "Conflict", ex.Message);
        }
        catch (ValidationException ex)
        {
            await WriteProblemDetails(context, StatusCodes.Status422UnprocessableEntity, "Validation failed", ex.Message);
        }
        catch (Exception ex)
        {
            // The full exception goes to the log, never to the client.
            _logger.LogError(ex, "Unhandled exception. TraceId: {TraceId}", GetTraceId(context));
            await WriteProblemDetails(context, StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.", "Please contact support with your traceId.");
        }
    }

    // ===== 5.3 Writing the ProblemDetails body (notes §5.3) =====
    private static async Task WriteProblemDetails(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;

        var problem = new ProblemDetails
        {
            Type = TypeFor(status),
            Title = title,
            Status = status,
            Detail = detail,
            Instance = ctx.Request.Path,
        };
        problem.Extensions["traceId"] = GetTraceId(ctx);

        // ⚠️ Pass the content type here: WriteAsJsonAsync(problem) alone resets it to application/json.
        await ctx.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json");
    }

    // The same id ASP.NET Core puts in its own ProblemDetails bodies.
    private static string GetTraceId(HttpContext ctx) => Activity.Current?.Id ?? ctx.TraceIdentifier;

    // A link to the HTTP standard's section for each status code (what ASP.NET Core itself uses).
    private static string TypeFor(int status) => status switch
    {
        403 => "https://tools.ietf.org/html/rfc9110#section-15.5.4",
        404 => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
        409 => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
        422 => "https://tools.ietf.org/html/rfc9110#section-15.5.21",
        _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1",
    };
}
