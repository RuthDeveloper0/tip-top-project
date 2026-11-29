using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UpdateCommentDTO
{
    [Required, StringLength(500)]
    public string Content { get; set; } = string.Empty;
}