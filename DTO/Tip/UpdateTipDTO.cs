using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UpdateTipDTO
{
    public int? CategoryId { get; set; }

    [StringLength(80)]
    public string? Title { get; set; }

    [StringLength(1000)]
    public string? Description { get; set; }

    [StringLength(20)]
    public string? MediaType { get; set; }

    [StringLength(255)]
    public string? MediaPath { get; set; }

    [StringLength(255)]
    public string? ThumbnailPath { get; set; }
}