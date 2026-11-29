using System.ComponentModel.DataAnnotations;

namespace DTO;

public class CreateTipViewDTO
{
    [Required]
    public int TipId { get; set; }

    public int? UserId { get; set; }

    [Required, StringLength(64)]
    public string SessionId { get; set; } = string.Empty;
}