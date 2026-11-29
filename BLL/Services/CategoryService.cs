using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoriesRepository _repo;
    private readonly IMapper _mapper;

    public CategoryService(ICategoriesRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<CategoryDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<CategoryDTO>(entity);
    }

    public async Task<List<CategoryDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<CategoryDTO>>(list);
    }

    public async Task<CategoryDTO> CreateAsync(CreateCategoryDTO dto)
    {
        if (await _repo.ExistsByNameAsync(dto.Name))
            throw new InvalidOperationException("קטגוריה בשם זה כבר קיימת");

        var entity = _mapper.Map<Category>(dto);
        var added = await _repo.AddAsync(entity);
        return _mapper.Map<CategoryDTO>(added);
    }

    public async Task<CategoryDTO?> UpdateAsync(int id, UpdateCategoryDTO dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;

        if (dto.Name != null)
        {
            var sameName = await _repo.GetByNameAsync(dto.Name);
            if (sameName != null && sameName.CategoryId != id)
                throw new InvalidOperationException("קטגוריה בשם זה כבר קיימת");
        }

        _mapper.Map(dto, entity);
        var updated = await _repo.UpdateAsync(entity);
        return updated == null ? null : _mapper.Map<CategoryDTO>(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}