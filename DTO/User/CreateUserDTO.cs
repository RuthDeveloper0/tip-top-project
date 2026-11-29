using System.ComponentModel.DataAnnotations;

namespace DTO;

// יצירת משתמש על ידי מנהל (כולל קביעת תפקיד)
public class CreateUserDTO
{
    [Required, StringLength(20, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6), StringLength(100)]
    public string Password { get; set; } = string.Empty;

    // admin / contributor
    public string Role { get; set; } = "contributor";
}