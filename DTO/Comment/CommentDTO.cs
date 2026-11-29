namespace DTO;

public class CommentDTO
{
    public int CommentId { get; set; }
    public int TipId { get; set; }
    public int UserId { get; set; }
    public string Content { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}