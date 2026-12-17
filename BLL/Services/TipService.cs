using Microsoft.AspNetCore.Http;
using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class TipService : ITipService
{
    private readonly ITipsRepository _repo;
    private readonly IMapper _mapper;
    private readonly IMediaService _mediaService;

    public TipService(ITipsRepository repo, IMapper mapper, IMediaService mediaService)
    {
        _repo = repo;
        _mapper = mapper;
        _mediaService = mediaService;
    }

    public async Task<TipDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<TipDTO>(entity);
    }

    public async Task<List<TipDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<List<TipDTO>> GetByCategoryIdAsync(int categoryId)
    {
        var list = await _repo.GetByCategoryIdAsync(categoryId);
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<List<TipDTO>> GetByUserIdAsync(int userId)
    {
        var list = await _repo.GetByUserIdAsync(userId);
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<List<TipDTO>> SearchByTitleAsync(string text)
    {
        var list = await _repo.SearchByTitleAsync(text);
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<List<TipDTO>> GetTopRatedAsync(int count)
    {
        var list = await _repo.GetTopRatedAsync(count);
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<List<TipDTO>> GetMostViewedAsync(int count)
    {
        var list = await _repo.GetMostViewedAsync(count);
        return _mapper.Map<List<TipDTO>>(list);
    }

    public async Task<TipDTO> CreateAsync(CreateTipDTO dto)
    {
        var entity = _mapper.Map<Tip>(dto);
        entity.ViewCount = 0;
        entity.RatingCount = 0;
        entity.RatingAvg = 0;

        var added = await _repo.AddAsync(entity);
        return _mapper.Map<TipDTO>(added);
    }

    public async Task<TipDTO> CreateWithVideoAsync(CreateTipDTO dto, IFormFile video)
    {
        // קודם שומרים את הסרטון, ומקבלים את הנתיב שלו
        var videoPath = await _mediaService.SaveFileAsync(video, "tips");

        var entity = _mapper.Map<Tip>(dto);
        entity.MediaType = "video";
        entity.MediaPath = videoPath;
        entity.ViewCount = 0;
        entity.RatingCount = 0;
        entity.RatingAvg = 0;

        try
        {
            var added = await _repo.AddAsync(entity);
            return _mapper.Map<TipDTO>(added);
        }
        catch
        {
            // אם השמירה בבסיס הנתונים נכשלה – מוחקים את הסרטון
            _mediaService.DeleteFile(videoPath);
            throw;
        }
    }

    public async Task<TipDTO?> UpdateAsync(int id, UpdateTipDTO dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(dto, entity);
        var updated = await _repo.UpdateAsync(entity);
        return updated == null ? null : _mapper.Map<TipDTO>(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}