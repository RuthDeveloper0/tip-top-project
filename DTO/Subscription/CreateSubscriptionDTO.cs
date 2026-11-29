using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateSubscriptionDTO
{
    [Required]
    public int UserId { get; set; }

    [Required]
    public int CategoryId { get; set; }
}