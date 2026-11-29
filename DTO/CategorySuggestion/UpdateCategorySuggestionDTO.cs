using System.ComponentModel.DataAnnotations;

namespace DTO;

// החלטת מנהל: Status = approved / rejected
public class UpdateCategorySuggestionDTO
{
    [Required]
    public string Status { get; set; } = string.Empty;

    // קוד המנהל שהחליט
    public int? DecidedByUserId { get; set; }

    [StringLength(255)]
    public string? RejectionReason { get; set; }
}