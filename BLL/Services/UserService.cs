using System.Security.Cryptography;
using AutoMapper;
using DAL.Models;
using DAL.Repositories;
using DTO;

namespace BLL.Services;

public class UserService : IUserService
{
    private const int Iterations = 100_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;

    private readonly IUsersRepository _repo;
    private readonly IMapper _mapper;

    public UserService(IUsersRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<UserDTO?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity == null ? null : _mapper.Map<UserDTO>(entity);
    }

    public async Task<List<UserDTO>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<List<UserDTO>>(list);
    }

    public async Task<UserDTO> RegisterAsync(RegisterDTO dto)
    {
        await EnsureUniqueAsync(dto.Username, dto.Email, null);

        var user = _mapper.Map<User>(dto);
        user.Role = "contributor";
        user.PasswordHash = HashPassword(dto.Password);

        var added = await _repo.AddAsync(user);
        return _mapper.Map<UserDTO>(added);
    }

    public async Task<UserDTO> CreateAsync(CreateUserDTO dto)
    {
        await EnsureUniqueAsync(dto.Username, dto.Email, null);

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = HashPassword(dto.Password);

        var added = await _repo.AddAsync(user);
        return _mapper.Map<UserDTO>(added);
    }

    public async Task<UserDTO?> LoginAsync(LoginDTO dto)
    {
        var user = await _repo.GetByUsernameAsync(dto.UsernameOrEmail)
                   ?? await _repo.GetByEmailAsync(dto.UsernameOrEmail);

        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            return null;

        return _mapper.Map<UserDTO>(user);
    }

    public async Task<UserDTO?> UpdateAsync(int id, UpdateUserDTO dto)
    {
        var user = await _repo.GetByIdAsync(id);
        if (user == null) return null;

        await EnsureUniqueAsync(dto.Username, dto.Email, id);

        _mapper.Map(dto, user);
        var updated = await _repo.UpdateAsync(user);
        return updated == null ? null : _mapper.Map<UserDTO>(updated);
    }

    public async Task<bool> ChangePasswordAsync(int userId, string newPassword)
    {
        var user = await _repo.GetByIdAsync(userId);
        if (user == null) return false;

        user.PasswordHash = HashPassword(newPassword);
        var updated = await _repo.UpdateAsync(user);
        return updated != null;
    }

    public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

    private async Task EnsureUniqueAsync(string? username, string? email, int? excludeId)
    {
        if (username != null)
        {
            var byName = await _repo.GetByUsernameAsync(username);
            if (byName != null && byName.UserId != excludeId)
                throw new InvalidOperationException("שם המשתמש תפוס");
        }

        if (email != null)
        {
            var byEmail = await _repo.GetByEmailAsync(email);
            if (byEmail != null && byEmail.UserId != excludeId)
                throw new InvalidOperationException("כתובת המייל כבר רשומה");
        }
    }

    // הצפנה חד-כיוונית: iterations.salt.hash
    private static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    private static bool VerifyPassword(string password, string stored)
    {
        var parts = stored.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out var iterations)) return false;

        var salt = Convert.FromBase64String(parts[1]);
        var expected = Convert.FromBase64String(parts[2]);
        var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}