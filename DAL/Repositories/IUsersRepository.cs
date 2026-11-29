using DAL.Models;

namespace DAL.Repositories
{
    public interface IUsersRepository
    {
        // החזרת משתמש לפי קוד (כולל הטיפים שהעלה)
        Task<User?> GetByIdAsync(int id);

        // החזרת רשימת כל המשתמשים
        Task<List<User>> GetAllAsync();

        // הוספת משתמש חדש
        Task<User> AddAsync(User user);

        // עדכון משתמש
        Task<User?> UpdateAsync(User user);

        // מחיקת משתמש לפי קוד
        Task<bool> DeleteAsync(int id);

        // החזרת משתמש לפי שם משתמש (לצורך התחברות)
        Task<User?> GetByUsernameAsync(string username);

        // החזרת משתמש לפי כתובת מייל (לצורך התחברות ואיפוס סיסמה)
        Task<User?> GetByEmailAsync(string email);

        // בדיקה אם שם משתמש כבר תפוס
        Task<bool> ExistsByUsernameAsync(string username);

        // בדיקה אם כתובת מייל כבר רשומה
        Task<bool> ExistsByEmailAsync(string email);
    }
}
