using DTO;

namespace BLL.Services;

public interface IUserService
{
    Task<UserDTO?> GetByIdAsync(int id);
    Task<List<UserDTO>> GetAllAsync();
    // הרשמה רגילה: Role=contributor, Status=active
    Task<UserDTO> RegisterAsync(RegisterDTO dto);
    // יצירה על ידי מנהל
    Task<UserDTO> CreateAsync(CreateUserDTO dto);
    // null = פרטים שגויים; UnauthorizedAccessException = משתמש חסום
    Task<UserDTO?> LoginAsync(LoginDTO dto);
    Task<UserDTO?> UpdateAsync(int id, UpdateUserDTO dto);
    Task<bool> ChangePasswordAsync(int userId, string newPassword);
    Task<bool> DeleteAsync(int id);
}