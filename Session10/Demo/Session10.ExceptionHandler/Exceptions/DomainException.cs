namespace Session10.ExceptionHandler.Exceptions;

// ===== One base class that knows its own status code (notes §7) =====
// Add a new error = add a new class. The handler never changes.
public abstract class DomainException(string message, int statusCode, string title) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
    public string Title { get; } = title;
}

public class NotFoundException(string message)
    : DomainException(message, StatusCodes.Status404NotFound, "Resource not found");

public class ConflictException(string message)
    : DomainException(message, StatusCodes.Status409Conflict, "Conflict");

public class BusinessRuleException(string message)
    : DomainException(message, StatusCodes.Status422UnprocessableEntity, "Business rule violated");
