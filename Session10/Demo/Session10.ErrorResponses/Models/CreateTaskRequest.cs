using System.ComponentModel.DataAnnotations;

namespace Session10.ErrorResponses.Models;

// The request body for POST /api/errors/tasks (notes §4.3).
public class CreateTaskRequest : IValidatableObject
{
    [Required]
    public string? Title { get; set; }

    public DateTime? DueDate { get; set; }

    // A rule that needs code, not just an attribute: runs after the attributes pass.
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DueDate is not null && DueDate.Value.Date <= DateTime.UtcNow.Date)
        {
            yield return new ValidationResult("DueDate must be in the future.", [nameof(DueDate)]);
        }
    }
}
