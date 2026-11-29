using DAL.Models;

namespace DAL.Repositories
{
    public interface ITipsRepository
    {
        // החזרת טיפ לפי קוד (כולל קטגוריה, כותב, דירוגים ותגובות)
        Task<Tip?> GetByIdAsync(int id);

        // החזרת רשימת כל הטיפים
        Task<List<Tip>> GetAllAsync();

        // הוספת טיפ חדש
        Task<Tip> AddAsync(Tip tip);

        // עדכון טיפ
        Task<Tip?> UpdateAsync(Tip tip);

        // מחיקת טיפ לפי קוד
        Task<bool> DeleteAsync(int id);

        // כל הטיפים בקטגוריה מסוימת
        Task<List<Tip>> GetByCategoryIdAsync(int categoryId);

        // כל הטיפים שהעלה משתמש מסוים
        Task<List<Tip>> GetByUserIdAsync(int userId);

        // חיפוש טיפים לפי מילה בכותרת
        Task<List<Tip>> SearchByTitleAsync(string text);

        // הטיפים עם הדירוג הגבוה ביותר
        Task<List<Tip>> GetTopRatedAsync(int count);

        // הטיפים הנצפים ביותר
        Task<List<Tip>> GetMostViewedAsync(int count);

        // הגדלת מונה הצפיות ב-1
        Task IncrementViewCountAsync(int tipId);

        // עדכון ממוצע הדירוגים ומספר המדרגים
        Task UpdateRatingStatsAsync(int tipId, decimal avgRating, int countRating);
    }
}
