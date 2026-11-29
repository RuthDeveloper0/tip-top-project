namespace DTO;

public class PasswordResetDTO
{
    public int ResetId { get; set; }
    public int UserId { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool Used { get; set; }
    public DateTime CreatedAt { get; set; }
}