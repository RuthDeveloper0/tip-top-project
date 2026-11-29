using DTO;

namespace BLL.Services;

public interface IResetPasswordService
{
    Task<PasswordResetDTO?> GetByIdAsync(int id);
    // יוצר בקשה ומחזיר את הקוד הגלוי (לשליחה במייל). null אם המייל לא קיים או המשתמש חסום
    Task<string?> CreateAsync(CreatePasswordResetDTO dto);
    // מאמת את הקוד ומחליף סיסמה. false אם הקוד שגוי, פג או כבר נוצל
    Task<bool> CompleteAsync(CompletePasswordResetDTO dto);
}