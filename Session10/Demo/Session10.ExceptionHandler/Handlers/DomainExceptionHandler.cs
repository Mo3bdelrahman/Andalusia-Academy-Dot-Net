using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Session10.ExceptionHandler.Exceptions;

namespace Session10.ExceptionHandler.Handlers;

// ===== One IExceptionHandler (notes §7) =====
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

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        int status = exception is DomainException d ? d.StatusCode : StatusCodes.Status500InternalServerError;
        if (status == 500)
            _logger.LogError(exception, "Unhandled exception");     // .NET 10 won't log it for you

        httpContext.Response.StatusCode = status;
        // IProblemDetailsService adds type, traceId and our CustomizeProblemDetails (instance).
        return await _problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = exception is DomainException domain
                ? new ProblemDetails { Status = status, Title = domain.Title, Detail = domain.Message }
                : new ProblemDetails { Title = "An unexpected error occurred.",
                                       Detail = "Please contact support with your traceId." },
        });
    }
}
