using DAL.Models;

namespace DAL.Repositories
{
    public interface ICommentRepository
    {
        // החזרת תגובה לפי קוד
        Task<Comment?> GetByIdAsync(int id);

        // החזרת רשימת כל התגובות
        Task<List<Comment>> GetAllAsync();

        // הוספת תגובה חדשה
        Task<Comment> AddAsync(Comment comment);

        // עדכון תגובה
        Task<Comment?> UpdateAsync(Comment comment);

        // מחיקת תגובה לפי קוד
        Task<bool> DeleteAsync(int id);

        // החזרת כל התגובות על טיפ מסוים
        Task<List<Comment>> GetByTipIdAsync(int tipId);

        // החזרת כל התגובות של משתמש מסוים
        Task<List<Comment>> GetByUserIdAsync(int userId);

        // ספירת התגובות על טיפ
        Task<int> CountByTipIdAsync(int tipId);
    }
}
