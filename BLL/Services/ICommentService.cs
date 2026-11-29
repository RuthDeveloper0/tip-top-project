using DTO;

namespace BLL.Services;

public interface ICommentService
{
    Task<CommentDTO?> GetByIdAsync(int id);
    Task<List<CommentDTO>> GetAllAsync();
    Task<List<CommentDTO>> GetByTipIdAsync(int tipId);
    Task<List<CommentDTO>> GetByUserIdAsync(int userId);
    Task<CommentDTO> CreateAsync(CreateCommentDTO dto);
    Task<CommentDTO?> UpdateAsync(int id, UpdateCommentDTO dto);
    Task<bool> DeleteAsync(int id);
}