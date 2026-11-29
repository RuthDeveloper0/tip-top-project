using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateRatingDTO
{
    [Required]
    public int TipId { get; set; }

    [Range(1, 5)]
    public int Score { get; set; }
}