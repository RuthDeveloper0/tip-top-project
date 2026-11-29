using DAL.Models;

namespace DAL.Repositories
{
    public interface ICategorySubscriptionRepository
    {
        // החזרת מנוי לפי קוד
        Task<CategorySubscription?> GetByIdAsync(int id);

        // החזרת רשימת כל המנויים
        Task<List<CategorySubscription>> GetAllAsync();

        // הוספת מנוי חדש
        Task<CategorySubscription> AddAsync(CategorySubscription subscription);

        // עדכון מנוי
        Task<CategorySubscription?> UpdateAsync(CategorySubscription subscription);

        // מחיקת מנוי לפי קוד
        Task<bool> DeleteAsync(int id);

        // החזרת כל המנויים של משתמש מסוים
        Task<List<CategorySubscription>> GetByUserIdAsync(int userId);

        // החזרת כל המנויים של קטגוריה מסוימת (למשל לשליחת עדכונים)
        Task<List<CategorySubscription>> GetByCategoryIdAsync(int categoryId);

        // בדיקה אם משתמש כבר מנוי לקטגוריה
        Task<bool> ExistsAsync(int userId, int categoryId);

        // ביטול מנוי של משתמש לקטגוריה
        Task<bool> DeleteByUserAndCategoryAsync(int userId, int categoryId);
    }
}
