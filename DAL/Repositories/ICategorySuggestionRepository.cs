using DAL.Models;

namespace DAL.Repositories
{
    public interface ICategorySuggestionRepository
    {
        // החזרת הצעה לפי קוד
        Task<CategorySuggestion?> GetByIdAsync(int id);

        // החזרת רשימת כל ההצעות
        Task<List<CategorySuggestion>> GetAllAsync();

        // הוספת הצעה חדשה
        Task<CategorySuggestion> AddAsync(CategorySuggestion suggestion);

        // עדכון הצעה (למשל החלטת מנהל)
        Task<CategorySuggestion?> UpdateAsync(CategorySuggestion suggestion);

        // מחיקת הצעה לפי קוד
        Task<bool> DeleteAsync(int id);

        // החזרת כל ההצעות של משתמש מסוים
        Task<List<CategorySuggestion>> GetByUserIdAsync(int userId);

        // החזרת כל ההצעות שמנהל מסוים החליט עליהן
        Task<List<CategorySuggestion>> GetByDecidedByAsync(int adminUserId);
    }
}
