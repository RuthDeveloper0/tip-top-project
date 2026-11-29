using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class ResetPasswordService : IResetPasswordService
{
    private readonly IPasswordResetsRepository _repo;
    private readonly IUsersRepository _usersRepo;
    private readonly IUserService _userService;
    private readonly IMapper _mapper;

    public ResetPasswordService(IPasswordResetsRepository repo, IUsersRepository usersRepo,
                                IUserService userService, IMapper mapper)
    {
        _repo = repo;
        _usersRepo = usersRepo;
        _userService = userService;
        _mapper = mapper;
    }

    public async Task<PasswordResetDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<PasswordResetDTO>(entity);
    }

    public async Task<string?> CreateAsync(CreatePasswordResetDTO dto)
    {
        var user = await _usersRepo.GetByEmailAsync(dto.Email);
        if (user == null) return null;

        var rawToken = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

        var reset = new PasswordReset
        {
            UserId = user.UserId,
            TokenHash = HashToken(rawToken),
            ExpiresAt = DateTime.Now.AddMinutes(30),
            Used = false,
            CreatedAt = DateTime.Now
        };

        await _repo.AddAsync(reset);
        return rawToken;
    }

    public async Task<bool> CompleteAsync(CompletePasswordResetDTO dto)
    {
        var reset = await _repo.GetByHashTokenAsync(HashToken(dto.Token));
        if (reset == null || reset.Used || reset.ExpiresAt < DateTime.Now)
            return false;

        var changed = await _userService.ChangePasswordAsync(reset.UserId, dto.NewPassword);
        if (!changed) return false;

        return await _repo.MarkAsUsedAsync(reset.ResetId);
    }

    private static string HashToken(string token)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}