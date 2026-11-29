using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreatePasswordResetDTO
{
    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;
}