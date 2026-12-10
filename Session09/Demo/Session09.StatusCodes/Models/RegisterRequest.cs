using System.ComponentModel.DataAnnotations;

namespace Session09.StatusCodes.Models;

// [ApiController] checks these attributes BEFORE the action runs → automatic 400 (notes §5.3).
public class RegisterRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}
