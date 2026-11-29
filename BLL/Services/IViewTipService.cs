using DTO;

namespace BLL.Services;

public interface IViewTipService
{
    Task<TipViewDTO?> GetByIdAsync(int id);
    Task<List<TipViewDTO>> GetAllAsync();
    Task<List<TipViewDTO>> GetByTipIdAsync(int tipId);
    // מחזיר null כשהצפייה לא נספרת (תורם בטיפ שלו / אותה שיחה כבר צפתה)
    Task<TipViewDTO?> CreateAsync(CreateTipViewDTO dto);
    Task<bool> DeleteAsync(int id);
}