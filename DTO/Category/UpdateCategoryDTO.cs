using System.ComponentModel.DataAnnotations;

namespace DTO;

public class UpdateCategoryDTO
{
    [StringLength(50)]
    public string? Name { get; set; }

    [StringLength(255)]
    public string? ImagePath { get; set; }
}