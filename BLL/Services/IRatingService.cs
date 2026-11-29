using DTO;

namespace BLL.Services;

public interface IRatingService
{
    Task<RatingDTO?> GetByIdAsync(int id);
    Task<List<RatingDTO>> GetAllAsync();
    Task<List<RatingDTO>> GetByTipIdAsync(int tipId);
    // זורק KeyNotFoundException (טיפ לא קיים) / InvalidOperationException (כפילות או דירוג עצמי)
    Task<RatingDTO> CreateAsync(CreateRatingDTO dto);
    Task<bool> DeleteAsync(int id);
}