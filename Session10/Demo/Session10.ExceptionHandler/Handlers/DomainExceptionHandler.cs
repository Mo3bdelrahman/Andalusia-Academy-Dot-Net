using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Session10.ExceptionHandler.Exceptions;

namespace Session10.ExceptionHandler.Handlers;

// ===== 7.2 IExceptionHandler (notes §7.2) =====
// Return true = "I handled it". Return false = "not mine": the next handler (or the default 500) runs.
public class DomainExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetails;
    private readonly ILogger<DomainExceptionHandler> _logger;

    public DomainExceptionHandler(IProblemDetailsService problemDetails, ILogger<DomainExceptionHandler> logger)
    {
        _problemDetails = problemDetails;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        if (exception is not DomainException domain)
        {
            // ⚠️ .NET 10: once a handler returns true the framework stops logging it, so log 500s yourself.
            _logger.LogError(exception, "Unhandled exception");
            httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
            return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
            {
                HttpContext = httpContext,
                Exception = exception,
                ProblemDetails = new ProblemDetails
                {
                    Title = "An unexpected error occurred.",
                    Detail = "Please contact support with your traceId.",
                },
            });
        }

        httpContext.Response.StatusCode = domain.StatusCode;
        // IProblemDetailsService adds type, traceId and our CustomizeProblemDetails (instance).
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = domain.StatusCode,
                Title = domain.Title,
                Detail = domain.Message,
            },
        });
    }
}
