using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class SuggestionCategoryService : ISuggestionCategoryService
{
    private readonly ICategorySuggestionRepository _repo;
    private readonly IUsersRepository _usersRepo;
    private readonly IMapper _mapper;

    public SuggestionCategoryService(ICategorySuggestionRepository repo,
                                     IUsersRepository usersRepo, IMapper mapper)
    {
        _repo = repo;
        _usersRepo = usersRepo;
        _mapper = mapper;
    }

    public async Task<CategorySuggestionDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<CategorySuggestionDTO>(entity);
    }

    public async Task<List<CategorySuggestionDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<CategorySuggestionDTO>>(list);
    }

    public async Task<List<CategorySuggestionDTO>> GetByStatusAsync(string status)
    {
        var list = (await _repo.GetAllAsync()).Where(s => s.Status == status).ToList();
        return _mapper.Map<List<CategorySuggestionDTO>>(list);
    }

    public async Task<List<CategorySuggestionDTO>> GetByUserIdAsync(int userId)
    {
        var list = await _repo.GetByUserIdAsync(userId);
        return _mapper.Map<List<CategorySuggestionDTO>>(list);
    }

    public async Task<CategorySuggestionDTO> CreateAsync(CreateCategorySuggestionDTO dto)
    {
        var entity = _mapper.Map<CategorySuggestion>(dto);
        entity.Status = "pending";
        entity.CreatedAt = DateTime.Now;

        var added = await _repo.AddAsync(entity);
        return _mapper.Map<CategorySuggestionDTO>(added);
    }

    public async Task<CategorySuggestionDTO?> UpdateAsync(int id, UpdateCategorySuggestionDTO dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(dto, entity);
        entity.DecidedAt = DateTime.Now;

        if (dto.DecidedByUserId != null)
        {
            var admin = await _usersRepo.GetByIdAsync(dto.DecidedByUserId.Value);
            if (admin == null)
                throw new KeyNotFoundException($"משתמש {dto.DecidedByUserId} לא נמצא");
            entity.DecidedByUser = admin;
        }

        var updated = await _repo.UpdateAsync(entity);
        return updated == null ? null : _mapper.Map<CategorySuggestionDTO>(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}