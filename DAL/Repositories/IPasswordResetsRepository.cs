using DAL.Models;

namespace DAL.Repositories
{
    public interface IPasswordResetsRepository
    {
        // החזרת בקשת איפוס לפי קוד
        Task<PasswordReset?> GetByIdAsync(int id);

        // החזרת רשימת כל הבקשות
        Task<List<PasswordReset>> GetAllAsync();

        // הוספת בקשת איפוס חדשה
        Task<PasswordReset> AddAsync(PasswordReset reset);

        // עדכון בקשת איפוס
        Task<PasswordReset?> UpdateAsync(PasswordReset reset);

        // מחיקת בקשה לפי קוד
        Task<bool> DeleteAsync(int id);

        // החזרת בקשה לפי הקוד המוצפן שבקישור
        Task<PasswordReset?> GetByHashTokenAsync(string hashToken);

        // החזרת כל הבקשות של משתמש
        Task<List<PasswordReset>> GetByUserIdAsync(int userId);

        // סימון בקשה כמנוצלת (הקישור חד-פעמי)
        Task<bool> MarkAsUsedAsync(int id);

        // מחיקת בקשות שפג תוקפן
        Task<int> DeleteExpiredAsync();
    }
}
