using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TipsRepository : ITipsRepository
    {
        private readonly TipTopDbContext _context;

        public TipsRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת טיפ לפי קוד, עם כל קשרי הגומלין שלו
        public async Task<Tip?> GetByIdAsync(int id)
        {
            return await _context.Tips
                .Include(t => t.Category)
                .Include(t => t.User)
                .Include(t => t.Ratings)
                .Include(t => t.Comments)
                .FirstOrDefaultAsync(t => t.TipId == id);
        }

        // החזרת כל הטיפים, כולל קטגוריה וכותב
        public async Task<List<Tip>> GetAllAsync()
        {
            return await _context.Tips
                .Include(t => t.Category)
                .Include(t => t.User)
                .ToListAsync();
        }

        // הוספת טיפ
        public async Task<Tip> AddAsync(Tip tip)
        {
            await _context.Tips.AddAsync(tip);
            await _context.SaveChangesAsync();
            return tip;
        }

        // עדכון טיפ
        public async Task<Tip?> UpdateAsync(Tip tip)
        {
            var exists = await _context.Tips.AnyAsync(t => t.TipId == tip.TipId);
            if (!exists)
                return null;

            _context.Tips.Update(tip);
            await _context.SaveChangesAsync();
            return tip;
        }

        // מחיקת טיפ
        public async Task<bool> DeleteAsync(int id)
        {
            var tip = await _context.Tips.FindAsync(id);
            if (tip == null)
                return false;

            _context.Tips.Remove(tip);
            await _context.SaveChangesAsync();
            return true;
        }

        // כל הטיפים של קטגוריה
        public async Task<List<Tip>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Tips
                .Include(t => t.User)
                .Where(t => t.CategoryId == categoryId)
                .ToListAsync();
        }

        // כל הטיפים של תורם
        public async Task<List<Tip>> GetByUserIdAsync(int userId)
        {
            return await _context.Tips
                .Include(t => t.Category)
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

        // חיפוש לפי כותרת
        public async Task<List<Tip>> SearchByTitleAsync(string text)
        {
            return await _context.Tips
                .Include(t => t.Category)
                .Where(t => t.Title.Contains(text))
                .ToListAsync();
        }

        // הטיפים המדורגים ביותר
        public async Task<List<Tip>> GetTopRatedAsync(int count)
        {
            return await _context.Tips
                .Include(t => t.Category)
                .OrderByDescending(t => t.RatingAvg)
                .Take(count)
                .ToListAsync();
        }

        // הטיפים הנצפים ביותר
        public async Task<List<Tip>> GetMostViewedAsync(int count)
        {
            return await _context.Tips
                .Include(t => t.Category)
                .OrderByDescending(t => t.ViewCount)
                .Take(count)
                .ToListAsync();
        }

        // הגדלת מונה הצפיות
        public async Task IncrementViewCountAsync(int tipId)
        {
            var tip = await _context.Tips.FindAsync(tipId);
            if (tip == null)
                return;

            tip.ViewCount++;
            await _context.SaveChangesAsync();
        }

        // עדכון נתוני הדירוג בטבלת הטיפים אחרי דירוג חדש
        public async Task UpdateRatingStatsAsync(int tipId, decimal avgRating, int countRating)
        {
            var tip = await _context.Tips.FindAsync(tipId);
            if (tip == null)
                return;

            tip.RatingAvg = avgRating;
            tip.RatingCount = countRating;
            await _context.SaveChangesAsync();
        }
    }
}
