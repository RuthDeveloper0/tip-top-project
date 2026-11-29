using DTO;

namespace BLL.Services;

public interface ICategoryService
{
    Task<CategoryDTO?> GetByIdAsync(int id);
    Task<List<CategoryDTO>> GetAllAsync();
    Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto);
    Task<CategoryDTO?> UpdateAsync(int id, UpdateCategoryDTO dto);
    Task<bool> DeleteAsync(int id);
}