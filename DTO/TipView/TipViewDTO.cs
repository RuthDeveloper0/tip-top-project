namespace DTO;

public class TipViewDTO
{
    public int ViewId { get; set; }
    public int TipId { get; set; }
    public int? UserId { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public DateTime ViewedAt { get; set; }
}