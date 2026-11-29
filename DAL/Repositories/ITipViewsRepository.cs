using DAL.Models;

namespace DAL.Repositories
{
    public interface ITipViewsRepository
    {
        // החזרת צפייה לפי קוד
        Task<TipView?> GetByIdAsync(int id);

        // החזרת רשימת כל הצפיות
        Task<List<TipView>> GetAllAsync();

        // הוספת צפייה חדשה
        Task<TipView> AddAsync(TipView view);

        // עדכון צפייה
        Task<TipView?> UpdateAsync(TipView view);

        // מחיקת צפייה לפי קוד
        Task<bool> DeleteAsync(int id);

        // כל הצפיות בטיפ מסוים
        Task<List<TipView>> GetByTipIdAsync(int tipId);

        // כל הצפיות של משתמש מסוים
        Task<List<TipView>> GetByUserIdAsync(int userId);

        // בדיקה אם גולש באותה שיחה כבר צפה בטיפ (למניעת ספירה כפולה)
        Task<bool> ExistsInSessionAsync(int tipId, string sessionId);

        // מספר הצפיות בטיפ
        Task<int> CountByTipIdAsync(int tipId);
    }
}
