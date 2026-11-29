namespace DTO;

public class CategorySuggestionDTO
{
    public int SuggestionId { get; set; }
    public int? UserId { get; set; }
    public string SuggesterEmail { get; set; } = string.Empty;
    public string SuggestedName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    // AutoMapper ממפה אותו אוטומטית מ-DecidedByUser.UserId
    public int? DecidedByUserId { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DecidedAt { get; set; }
}