using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class RatingService : IRatingService
{
    private readonly IRatingsRepository _repo;
    private readonly ITipsRepository _tipsRepo;
    private readonly IMapper _mapper;

    public RatingService(IRatingsRepository repo, ITipsRepository tipsRepo, IMapper mapper)
    {
        _repo = repo;
        _tipsRepo = tipsRepo;
        _mapper = mapper;
    }

    public async Task<RatingDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<RatingDTO>(entity);
    }

    public async Task<List<RatingDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<RatingDTO>>(list);
    }

    public async Task<List<RatingDTO>> GetByTipIdAsync(int tipId)
    {
        var list = await _repo.GetByTipIdAsync(tipId);
        return _mapper.Map<List<RatingDTO>>(list);
    }

    public async Task<RatingDTO> CreateAsync(CreateRatingDTO dto)
    {
        if (await _tipsRepo.GetByIdAsync(dto.TipId) == null)
            throw new KeyNotFoundException($"טיפ {dto.TipId} לא נמצא");

        var rating = _mapper.Map<Rating>(dto);
        var added = await _repo.AddAsync(rating);

        await RefreshTipStatsAsync(dto.TipId);
        return _mapper.Map<RatingDTO>(added);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var rating = await _repo.GetByIdAsync(id);
        if (rating == null) return false;

        var tipId = rating.TipId;
        var deleted = await _repo.DeleteAsync(id);
        if (deleted) await RefreshTipStatsAsync(tipId);
        return deleted;
    }

    // מעדכן RatingAvg ו-RatingCount בטבלת Tip
    private async Task RefreshTipStatsAsync(int tipId)
    {
        var ratings = (await _repo.GetByTipIdAsync(tipId)).ToList();
        var avg = ratings.Count == 0
            ? 0m
            : Math.Round(ratings.Average(r => (decimal)r.Score), 1);

        await _tipsRepo.UpdateRatingStatsAsync(tipId, avg, ratings.Count);
    }
}