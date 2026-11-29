using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CategoriesRepository : ICategoriesRepository
    {
        private readonly TipTopDbContext _context;

        // הזרקת ה-DbContext
        public CategoriesRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת קטגוריה לפי קוד, כולל טעינת הטיפים
        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories
                .Include(c => c.Tips)
                .FirstOrDefaultAsync(c => c.CategoryId == id);
        }

        // החזרת כל הקטגוריות
        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        // הוספת קטגוריה ושמירה
        public async Task<Category> AddAsync(Category category)
        {
            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();
            return category;
        }

        // עדכון קטגוריה קיימת
        public async Task<Category?> UpdateAsync(Category category)
        {
            var exists = await _context.Categories.AnyAsync(c => c.CategoryId == category.CategoryId);
            if (!exists)
                return null;

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }

        // מחיקה לוגית: הקטגוריה נשארת בבסיס הנתונים אך מסומנת כמוסתרת
        public async Task<bool> DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return false;


            await _context.SaveChangesAsync();
            return true;
        }

        // החזרת קטגוריות פעילות בלבד
        public async Task<List<Category>> GetActiveAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        // חיפוש קטגוריה לפי שם
        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _context.Categories
                .FirstOrDefaultAsync(c => c.Name == name);
        }

        // בדיקה אם שם הקטגוריה כבר קיים (שם הקטגוריה ייחודי)
        public async Task<bool> ExistsByNameAsync(string name)
        {
            return await _context.Categories.AnyAsync(c => c.Name == name);
        }
    }
}
