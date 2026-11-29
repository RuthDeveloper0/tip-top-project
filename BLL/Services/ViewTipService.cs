using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class ViewTipService : IViewTipService
{
    private readonly ITipViewsRepository _repo;
    private readonly ITipsRepository _tipsRepo;
    private readonly IMapper _mapper;

    public ViewTipService(ITipViewsRepository repo, ITipsRepository tipsRepo, IMapper mapper)
    {
        _repo = repo;
        _tipsRepo = tipsRepo;
        _mapper = mapper;
    }

    public async Task<TipViewDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<TipViewDTO>(entity);
    }

    public async Task<List<TipViewDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<TipViewDTO>>(list);
    }

    public async Task<List<TipViewDTO>> GetByTipIdAsync(int tipId)
    {
        var list = await _repo.GetByTipIdAsync(tipId);
        return _mapper.Map<List<TipViewDTO>>(list);
    }

    public async Task<TipViewDTO?> CreateAsync(CreateTipViewDTO dto)
    {
        var tip = await _tipsRepo.GetByIdAsync(dto.TipId);
        if (tip == null)
            throw new KeyNotFoundException($"טיפ {dto.TipId} לא נמצא");

        // צפיית תורם בטיפ של עצמו לא נספרת
        if (dto.UserId != null && tip.UserId == dto.UserId)
            return null;

        // אותה שיחה נספרת פעם אחת לכל טיפ
        if (await _repo.ExistsInSessionAsync(dto.TipId, dto.SessionId))
            return null;

        var view = _mapper.Map<TipView>(dto);
        var added = await _repo.AddAsync(view);

        await _tipsRepo.IncrementViewCountAsync(dto.TipId);
        return _mapper.Map<TipViewDTO>(added);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}