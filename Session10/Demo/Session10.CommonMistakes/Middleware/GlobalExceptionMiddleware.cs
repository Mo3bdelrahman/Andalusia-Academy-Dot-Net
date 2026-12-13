using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Session10.CommonMistakes.Exceptions;

namespace Session10.CommonMistakes.Middleware;

// A short version of Session10.GlobalExceptionMiddleware: 404 for NotFoundException, 500 for the rest.
public class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (NotFoundException ex)
        {
            await Write(context, StatusCodes.Status404NotFound, "Resource not found", ex.Message);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await Write(context, StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.", "Please contact support with your traceId.");
        }
    }

    private static Task Write(HttpContext ctx, int status, string title, string detail)
    {
        ctx.Response.StatusCode = status;
        var problem = new ProblemDetails { Status = status, Title = title, Detail = detail, Instance = ctx.Request.Path };
        problem.Extensions["traceId"] = Activity.Current?.Id ?? ctx.TraceIdentifier;
        return ctx.Response.WriteAsJsonAsync(problem, (JsonSerializerOptions?)null, "application/problem+json");
    }
}
