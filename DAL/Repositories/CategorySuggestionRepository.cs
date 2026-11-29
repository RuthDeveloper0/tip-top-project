using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CategorySuggestionRepository : ICategorySuggestionRepository
    {
        private readonly TipTopDbContext _context;

        public CategorySuggestionRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת הצעה לפי קוד, כולל המציע והמנהל שהחליט
        public async Task<CategorySuggestion?> GetByIdAsync(int id)
        {
            return await _context.CategorySuggestions
                .Include(cs => cs.User)
                .Include(cs => cs.DecidedByUser)
                .FirstOrDefaultAsync(cs => cs.SuggestionId == id);
        }

        // החזרת כל ההצעות, מהחדשה לישנה
        public async Task<List<CategorySuggestion>> GetAllAsync()
        {
            return await _context.CategorySuggestions
                .Include(cs => cs.User)
                .Include(cs => cs.DecidedByUser)
                .OrderByDescending(cs => cs.CreatedAt)
                .ToListAsync();
        }

        // הוספת הצעה
        public async Task<CategorySuggestion> AddAsync(CategorySuggestion suggestion)
        {
            await _context.CategorySuggestions.AddAsync(suggestion);
            await _context.SaveChangesAsync();
            return suggestion;
        }

        // עדכון הצעה
        public async Task<CategorySuggestion?> UpdateAsync(CategorySuggestion suggestion)
        {
            var exists = await _context.CategorySuggestions
                .AnyAsync(cs => cs.SuggestionId == suggestion.SuggestionId);
            if (!exists)
                return null;

            _context.CategorySuggestions.Update(suggestion);
            await _context.SaveChangesAsync();
            return suggestion;
        }

        // מחיקת הצעה
        public async Task<bool> DeleteAsync(int id)
        {
            var suggestion = await _context.CategorySuggestions.FindAsync(id);
            if (suggestion == null)
                return false;

            _context.CategorySuggestions.Remove(suggestion);
            await _context.SaveChangesAsync();
            return true;
        }

        // כל ההצעות שהגיש משתמש מסוים
        public async Task<List<CategorySuggestion>> GetByUserIdAsync(int userId)
        {
            return await _context.CategorySuggestions
                .Include(cs => cs.DecidedByUser)
                .Where(cs => cs.UserId == userId)
                .ToListAsync();
        }

        // כל ההצעות שמנהל מסוים אישר או דחה
        public async Task<List<CategorySuggestion>> GetByDecidedByAsync(int adminUserId)
        {
            return await _context.CategorySuggestions
                .Include(cs => cs.User)
                .Where(cs => cs.DecidedByUser != null && cs.DecidedByUser.UserId == adminUserId)
                .ToListAsync();
        }
    }
}
