using DTO;

namespace BLL.Services;

public interface ISuggestionCategoryService
{
    Task<CategorySuggestionDTO?> GetByIdAsync(int id);
    Task<List<CategorySuggestionDTO>> GetAllAsync();
    Task<List<CategorySuggestionDTO>> GetByStatusAsync(string status);
    Task<List<CategorySuggestionDTO>> GetByUserIdAsync(int userId);
    Task<CategorySuggestionDTO> CreateAsync(CreateCategorySuggestionDTO dto);
    // החלטת מנהל (approved / rejected)
    Task<CategorySuggestionDTO?> UpdateAsync(int id, UpdateCategorySuggestionDTO dto);
    Task<bool> DeleteAsync(int id);
}