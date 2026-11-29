using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateCategorySuggestionDTO
{
    public int? UserId { get; set; }

    [Required, EmailAddress, StringLength(100)]
    public string SuggesterEmail { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string SuggestedName { get; set; } = string.Empty;
}