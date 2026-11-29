using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class CommentService : ICommentService
{
    private readonly ICommentRepository _repo;
    private readonly ITipsRepository _tipsRepo;
    private readonly IUsersRepository _usersRepo;
    private readonly IMapper _mapper;

    public CommentService(ICommentRepository repo, ITipsRepository tipsRepo,
                          IUsersRepository usersRepo, IMapper mapper)
    {
        _repo = repo;
        _tipsRepo = tipsRepo;
        _usersRepo = usersRepo;
        _mapper = mapper;
    }

    public async Task<CommentDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<CommentDTO>(entity);
    }

    public async Task<List<CommentDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<CommentDTO>>(list);
    }

    public async Task<List<CommentDTO>> GetByTipIdAsync(int tipId)
    {
        var list = await _repo.GetByTipIdAsync(tipId);
        return _mapper.Map<List<CommentDTO>>(list);
    }

    public async Task<List<CommentDTO>> GetByUserIdAsync(int userId)
    {
        var list = await _repo.GetByUserIdAsync(userId);
        return _mapper.Map<List<CommentDTO>>(list);
    }

    public async Task<CommentDTO> CreateAsync(CreateCommentDTO dto)
    {
        if (await _tipsRepo.GetByIdAsync(dto.TipId) == null)
            throw new KeyNotFoundException($"טיפ {dto.TipId} לא נמצא");

        if (await _usersRepo.GetByIdAsync(dto.UserId) == null)
            throw new KeyNotFoundException($"משתמש {dto.UserId} לא נמצא");

        var entity = _mapper.Map<Comment>(dto);
        var added = await _repo.AddAsync(entity);
        return _mapper.Map<CommentDTO>(added);
    }

    public async Task<CommentDTO?> UpdateAsync(int id, UpdateCommentDTO dto)
    {
        var entity = await _repo.GetByIdAsync(id);
        if (entity == null) return null;

        _mapper.Map(dto, entity);
        var updated = await _repo.UpdateAsync(entity);
        return updated == null ? null : _mapper.Map<CommentDTO>(updated);
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);
}