using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class TipViewsRepository : ITipViewsRepository
    {
        private readonly TipTopDbContext _context;

        public TipViewsRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת צפייה לפי קוד, כולל הטיפ והמשתמש
        public async Task<TipView?> GetByIdAsync(int id)
        {
            return await _context.TipViews
                .Include(tv => tv.Tip)
                .Include(tv => tv.User)
                .FirstOrDefaultAsync(tv => tv.ViewId == id);
        }

        // החזרת כל הצפיות
        public async Task<List<TipView>> GetAllAsync()
        {
            return await _context.TipViews
                .Include(tv => tv.Tip)
                .Include(tv => tv.User)
                .ToListAsync();
        }

        // הוספת צפייה
        public async Task<TipView> AddAsync(TipView view)
        {
            await _context.TipViews.AddAsync(view);
            await _context.SaveChangesAsync();
            return view;
        }

        // עדכון צפייה
        public async Task<TipView?> UpdateAsync(TipView view)
        {
            var exists = await _context.TipViews.AnyAsync(tv => tv.ViewId == view.ViewId);
            if (!exists)
                return null;

            _context.TipViews.Update(view);
            await _context.SaveChangesAsync();
            return view;
        }

        // מחיקת צפייה
        public async Task<bool> DeleteAsync(int id)
        {
            var view = await _context.TipViews.FindAsync(id);
            if (view == null)
                return false;

            _context.TipViews.Remove(view);
            await _context.SaveChangesAsync();
            return true;
        }

        // כל הצפיות בטיפ
        public async Task<List<TipView>> GetByTipIdAsync(int tipId)
        {
            return await _context.TipViews
                .Include(tv => tv.User)
                .Where(tv => tv.TipId == tipId)
                .ToListAsync();
        }

        // כל הצפיות של משתמש
        public async Task<List<TipView>> GetByUserIdAsync(int userId)
        {
            return await _context.TipViews
                .Include(tv => tv.Tip)
                .Where(tv => tv.UserId == userId)
                .ToListAsync();
        }

        // האם הגולש (לפי מזהה השיחה) כבר צפה בטיפ
        public async Task<bool> ExistsInSessionAsync(int tipId, string sessionId)
        {
            return await _context.TipViews
                .AnyAsync(tv => tv.TipId == tipId && tv.SessionId == sessionId);
        }

        // מספר הצפיות בטיפ
        public async Task<int> CountByTipIdAsync(int tipId)
        {
            return await _context.TipViews.CountAsync(tv => tv.TipId == tipId);
        }
    }
}
