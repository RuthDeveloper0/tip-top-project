using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateCategoryDTO
{
    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [StringLength(255)]
    public string? ImagePath { get; set; }
}