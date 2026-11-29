using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UpdateUserDTO
{
    [StringLength(20, MinimumLength = 3)]
    public string? Username { get; set; }

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }

    // admin / contributor (למנהל בלבד, יאכף בקונטרולר)
    public string? Role { get; set; }
}