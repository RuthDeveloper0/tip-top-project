using DAL.Models;

namespace DAL.Repositories
{
    public interface ICategoriesRepository
    {
        // החזרת קטגוריה לפי קוד (כולל הטיפים שלה)
        Task<Category?> GetByIdAsync(int id);

        // החזרת רשימת כל הקטגוריות
        Task<List<Category>> GetAllAsync();

        // הוספת קטגוריה חדשה
        Task<Category> AddAsync(Category category);

        // עדכון קטגוריה קיימת
        Task<Category?> UpdateAsync(Category category);

        // מחיקה לוגית של קטגוריה (הסתרה בלבד)
        Task<bool> DeleteAsync(int id);

        // החזרת קטגוריות פעילות בלבד (שלא הוסתרו)
        Task<List<Category>> GetActiveAsync();

        // החזרת קטגוריה לפי שם
        Task<Category?> GetByNameAsync(string name);

        // בדיקה אם קיימת קטגוריה בשם מסוים
        Task<bool> ExistsByNameAsync(string name);
    }
}
