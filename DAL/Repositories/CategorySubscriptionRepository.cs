using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CategorySubscriptionRepository : ICategorySubscriptionRepository
    {
        private readonly TipTopDbContext _context;

        public CategorySubscriptionRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת מנוי לפי קוד, כולל המשתמש והקטגוריה
        public async Task<CategorySubscription?> GetByIdAsync(int id)
        {
            return await _context.CategorySubscriptions
                .Include(cs => cs.User)
                .Include(cs => cs.Category)
                .FirstOrDefaultAsync(cs => cs.SubscriptionId == id);
        }

        // החזרת כל המנויים
        public async Task<List<CategorySubscription>> GetAllAsync()
        {
            return await _context.CategorySubscriptions
                .Include(cs => cs.User)
                .Include(cs => cs.Category)
                .ToListAsync();
        }

        // הוספת מנוי
        public async Task<CategorySubscription> AddAsync(CategorySubscription subscription)
        {
            await _context.CategorySubscriptions.AddAsync(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }

        // עדכון מנוי
        public async Task<CategorySubscription?> UpdateAsync(CategorySubscription subscription)
        {
            var exists = await _context.CategorySubscriptions
                .AnyAsync(cs => cs.SubscriptionId == subscription.SubscriptionId);
            if (!exists)
                return null;

            _context.CategorySubscriptions.Update(subscription);
            await _context.SaveChangesAsync();
            return subscription;
        }

        // מחיקת מנוי לפי קוד
        public async Task<bool> DeleteAsync(int id)
        {
            var subscription = await _context.CategorySubscriptions.FindAsync(id);
            if (subscription == null)
                return false;

            _context.CategorySubscriptions.Remove(subscription);
            await _context.SaveChangesAsync();
            return true;
        }

        // כל המנויים של משתמש, כולל פרטי הקטגוריה
        public async Task<List<CategorySubscription>> GetByUserIdAsync(int userId)
        {
            return await _context.CategorySubscriptions
                .Include(cs => cs.Category)
                .Where(cs => cs.UserId == userId)
                .ToListAsync();
        }

        // כל המנויים של קטגוריה, כולל פרטי המשתמש
        public async Task<List<CategorySubscription>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.CategorySubscriptions
                .Include(cs => cs.User)
                .Where(cs => cs.CategoryId == categoryId)
                .ToListAsync();
        }

        // בדיקה אם המשתמש כבר מנוי (הצירוף משתמש+קטגוריה ייחודי)
        public async Task<bool> ExistsAsync(int userId, int categoryId)
        {
            return await _context.CategorySubscriptions
                .AnyAsync(cs => cs.UserId == userId && cs.CategoryId == categoryId);
        }

        // ביטול מנוי לפי משתמש וקטגוריה
        public async Task<bool> DeleteByUserAndCategoryAsync(int userId, int categoryId)
        {
            var subscription = await _context.CategorySubscriptions
                .FirstOrDefaultAsync(cs => cs.UserId == userId && cs.CategoryId == categoryId);
            if (subscription == null)
                return false;

            _context.CategorySubscriptions.Remove(subscription);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
