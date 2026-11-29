using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CompletePasswordResetDTO
{
    [Required]
    public string Token { get; set; } = string.Empty;

    [Required, MinLength(6), StringLength(100)]
    public string NewPassword { get; set; } = string.Empty;
}