using System.ComponentModel.DataAnnotations;

namespace Session10.ValidationErrors.Models;

// ===== 8.1 Rules on the model (notes §8.1) =====
public class CreateTaskRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string? Title { get; set; }

    [Range(1, 5)]
    public int Priority { get; set; } = 3;

    public DateTime? DueDate { get; set; }
}
