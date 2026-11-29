using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class PasswordResetsRepository : IPasswordResetsRepository
    {
        private readonly TipTopDbContext _context;

        public PasswordResetsRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת בקשה לפי קוד, כולל המשתמש
        public async Task<PasswordReset?> GetByIdAsync(int id)
        {
            return await _context.PasswordResets
                .Include(pr => pr.User)
                .FirstOrDefaultAsync(pr => pr.ResetId == id);
        }

        // החזרת כל הבקשות
        public async Task<List<PasswordReset>> GetAllAsync()
        {
            return await _context.PasswordResets
                .Include(pr => pr.User)
                .ToListAsync();
        }

        // הוספת בקשה
        public async Task<PasswordReset> AddAsync(PasswordReset reset)
        {
            await _context.PasswordResets.AddAsync(reset);
            await _context.SaveChangesAsync();
            return reset;
        }

        // עדכון בקשה
        public async Task<PasswordReset?> UpdateAsync(PasswordReset reset)
        {
            var exists = await _context.PasswordResets.AnyAsync(pr => pr.ResetId == reset.ResetId);
            if (!exists)
                return null;

            _context.PasswordResets.Update(reset);
            await _context.SaveChangesAsync();
            return reset;
        }

        // מחיקת בקשה
        public async Task<bool> DeleteAsync(int id)
        {
            var reset = await _context.PasswordResets.FindAsync(id);
            if (reset == null)
                return false;

            _context.PasswordResets.Remove(reset);
            await _context.SaveChangesAsync();
            return true;
        }

        // איתור בקשה לפי הקוד המוצפן מהקישור
        public async Task<PasswordReset?> GetByHashTokenAsync(string hashToken)
        {
            return await _context.PasswordResets
                .Include(pr => pr.User)
                .FirstOrDefaultAsync(pr => pr.TokenHash == hashToken);
        }

        // כל הבקשות של משתמש, מהחדשה לישנה
        public async Task<List<PasswordReset>> GetByUserIdAsync(int userId)
        {
            return await _context.PasswordResets
                .Where(pr => pr.UserId == userId)
                .OrderByDescending(pr => pr.CreatedAt)
                .ToListAsync();
        }

        // סימון הבקשה כמנוצלת כדי שלא ניתן יהיה להשתמש בקישור שוב
        public async Task<bool> MarkAsUsedAsync(int id)
        {
            var reset = await _context.PasswordResets.FindAsync(id);
            if (reset == null)
                return false;

            reset.Used = true;
            await _context.SaveChangesAsync();
            return true;
        }

        // מחיקת כל הבקשות שתוקפן פג; מחזיר את מספר השורות שנמחקו
        public async Task<int> DeleteExpiredAsync()
        {
            var expired = await _context.PasswordResets
                .Where(pr => pr.ExpiresAt < DateTime.Now)
                .ToListAsync();

            _context.PasswordResets.RemoveRange(expired);
            await _context.SaveChangesAsync();
            return expired.Count;
        }
    }
}
