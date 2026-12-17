namespace DTO;

public class TipDTO
{
    public int TipId { get; set; }
    public int CategoryId { get; set; }
    public int UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public string? MediaPath { get; set; }
    public string? ThumbnailPath { get; set; }
    public string? MediaUrl { get; set; }
    public int ViewCount { get; set; }
    public int RatingCount { get; set; }
    public decimal RatingAvg { get; set; }
    public DateTime CreatedAt { get; set; }
}