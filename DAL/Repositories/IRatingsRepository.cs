using DAL.Models;

namespace DAL.Repositories
{
    public interface IRatingsRepository
    {
        // החזרת דירוג לפי קוד
        Task<Rating?> GetByIdAsync(int id);

        // החזרת רשימת כל הדירוגים
        Task<List<Rating>> GetAllAsync();

        // הוספת דירוג חדש
        Task<Rating> AddAsync(Rating rating);

        // עדכון דירוג
        Task<Rating?> UpdateAsync(Rating rating);

        // מחיקת דירוג לפי קוד
        Task<bool> DeleteAsync(int id);

        // כל הדירוגים של טיפ מסוים
        Task<List<Rating>> GetByTipIdAsync(int tipId);

        // ממוצע הדירוגים של טיפ
        Task<double> GetAverageByTipIdAsync(int tipId);

        // מספר הדירוגים של טיפ
        Task<int> CountByTipIdAsync(int tipId);
    }
}