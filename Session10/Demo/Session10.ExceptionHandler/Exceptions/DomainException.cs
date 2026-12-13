namespace Session10.ExceptionHandler.Exceptions;

// ===== 7.2 One base class that knows its own status code (notes §7.2) =====
// Add a new error = add a new class. The handler never changes.
public abstract class DomainException : Exception
{
    protected DomainException(string message, int statusCode, string title) : base(message)
    {
        StatusCode = statusCode;
        Title = title;
    }

    public int StatusCode { get; }
    public string Title { get; }
}

public class NotFoundException(string message)
    : DomainException(message, StatusCodes.Status404NotFound, "Resource not found");

public class ConflictException(string message)
    : DomainException(message, StatusCodes.Status409Conflict, "Conflict");

public class BusinessRuleException(string message)
    : DomainException(message, StatusCodes.Status422UnprocessableEntity, "Business rule violated");
