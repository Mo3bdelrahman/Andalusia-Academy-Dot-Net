namespace Session10.GlobalExceptionMiddleware.Exceptions;

// ===== 6.1 The domain exception hierarchy (notes §6.1) =====
// One class per kind of failure. The middleware maps each class to one status code.

public class NotFoundException : Exception            // → 404
{
    public NotFoundException(string message) : base(message) { }
}

public class ConflictException : Exception            // → 409
{
    public ConflictException(string message) : base(message) { }
}

public class ForbiddenException : Exception           // → 403
{
    public ForbiddenException(string message) : base(message) { }
}

// The deck's name for a broken business rule (→ 422). Not the same class as
// System.ComponentModel.DataAnnotations.ValidationException (notes §6.1).
public class ValidationException : Exception
{
    public ValidationException(string message) : base(message) { }
}
