using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class SubscriptionService : ISubscriptionService
{
    private readonly ICategorySubscriptionRepository _repo;
    private readonly IMapper _mapper;

    public SubscriptionService(ICategorySubscriptionRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<SubscriptionDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<SubscriptionDTO>(entity);
    }

    public async Task<List<SubscriptionDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<SubscriptionDTO>>(list);
    }

    public async Task<List<SubscriptionDTO>> GetByUserIdAsync(int userId)
    {
        var list = await _repo.GetByUserIdAsync(userId);
        return _mapper.Map<List<SubscriptionDTO>>(list);
    }

    public async Task<List<SubscriptionDTO>> GetByCategoryIdAsync(int categoryId)
    {
        var list = await _repo.GetByCategoryIdAsync(categoryId);
        return _mapper.Map<List<SubscriptionDTO>>(list);
    }

    public async Task<SubscriptionDTO> CreateAsync(CreateSubscriptionDTO dto)
    {
        if (await _repo.ExistsAsync(dto.UserId, dto.CategoryId))
            throw new InvalidOperationException("המשתמש כבר מנוי לקטגוריה זו");

        var entity = _mapper.Map<CategorySubscription>(dto);
        var added = await _repo.AddAsync(entity);
        return _mapper.Map<SubscriptionDTO>(added);
    }

    public async Task<SubscriptionDTO?> UpdateAsync(int id, UpdateSubscriptionDTO dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(dto, entity);
        var updated = await _repo.UpdateAsync(entity);
        return updated == null ? null : _mapper.Map<SubscriptionDTO>(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    public Task<bool> UnsubscribeAsync(int userId, int categoryId)
        => _repo.DeleteByUserAndCategoryAsync(userId, categoryId);
}