using Microsoft.AspNetCore.Http;
using DTO;

namespace BLL.Services;

public interface ITipService
{
    Task<TipDTO?> GetByIdAsync(int id);
    Task<List<TipDTO>> GetAllAsync();
    Task<List<TipDTO>> GetByCategoryIdAsync(int categoryId);
    Task<List<TipDTO>> GetByUserIdAsync(int userId);
    Task<List<TipDTO>> SearchByTitleAsync(string text);
    Task<List<TipDTO>> GetTopRatedAsync(int count);
    Task<List<TipDTO>> GetMostViewedAsync(int count);
    Task<TipDTO> CreateAsync(CreateTipDTO dto);
    Task<TipDTO> CreateWithVideoAsync(CreateTipDTO dto, IFormFile video);
    Task<TipDTO?> UpdateAsync(int id, UpdateTipDTO dto);
    Task<bool> DeleteAsync(int id);
}