using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateCommentDTO
{
    [Required]
    public int TipId { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required, StringLength(500)]
    public string Content { get; set; } = string.Empty;
}