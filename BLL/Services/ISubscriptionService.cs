using DTO;

namespace BLL.Services;

public interface ISubscriptionService
{
    Task<SubscriptionDTO?> GetByIdAsync(int id);
    Task<List<SubscriptionDTO>> GetAllAsync();
    Task<List<SubscriptionDTO>> GetByUserIdAsync(int userId);
    Task<List<SubscriptionDTO>> GetByCategoryIdAsync(int categoryId);
    Task<SubscriptionDTO> CreateAsync(CreateSubscriptionDTO dto);
    Task<SubscriptionDTO?> UpdateAsync(int id, UpdateSubscriptionDTO dto);
    Task<bool> DeleteAsync(int id);
    // ביטול מנוי של משתמש לקטגוריה
    Task<bool> UnsubscribeAsync(int userId, int categoryId);
}