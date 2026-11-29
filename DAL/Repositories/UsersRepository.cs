using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class UsersRepository : IUsersRepository
    {
        private readonly TipTopDbContext _context;

        public UsersRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת משתמש לפי קוד, כולל הטיפים שלו
        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                .Include(u => u.Tips)
                .FirstOrDefaultAsync(u => u.UserId == id);
        }

        // החזרת כל המשתמשים
        public async Task<List<User>> GetAllAsync()
        {
            return await _context.Users.ToListAsync();
        }

        // הוספת משתמש
        public async Task<User> AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // עדכון משתמש
        public async Task<User?> UpdateAsync(User user)
        {
            var exists = await _context.Users.AnyAsync(u => u.UserId == user.UserId);
            if (!exists)
                return null;

            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return user;
        }

        // מחיקת משתמש
        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // חיפוש לפי שם משתמש
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        // חיפוש לפי מייל
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        // בדיקת זמינות שם משתמש (שם משתמש ייחודי)
        public async Task<bool> ExistsByUsernameAsync(string username)
        {
            return await _context.Users.AnyAsync(u => u.Username == username);
        }

        // בדיקת זמינות מייל (מייל ייחודי)
        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }
    }
}
