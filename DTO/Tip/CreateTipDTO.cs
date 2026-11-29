using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateTipDTO
{
    [Required]
    public int CategoryId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required, StringLength(80)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    // image / video
    [Required, StringLength(20)]
    public string MediaType { get; set; } = "image";

    [StringLength(255)]
    public string? MediaPath { get; set; }

    [StringLength(255)]
    public string? ThumbnailPath { get; set; }
}