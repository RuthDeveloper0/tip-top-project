using System.ComponentModel.DataAnnotations;

namespace DTO;

public class LoginDTO
{
    // שם משתמש או מייל
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}