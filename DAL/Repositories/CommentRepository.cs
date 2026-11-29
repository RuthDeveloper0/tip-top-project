using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly TipTopDbContext _context;

        public CommentRepository(TipTopDbContext context)
        {
            _context = context;
        }

        // החזרת תגובה לפי קוד, כולל הטיפ והמשתמש
        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments
                .Include(c => c.Tip)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CommentId == id);
        }

        // החזרת כל התגובות
        public async Task<List<Comment>> GetAllAsync()
        {
            return await _context.Comments
                .Include(c => c.Tip)
                .Include(c => c.User)
                .ToListAsync();
        }

        // הוספת תגובה
        public async Task<Comment> AddAsync(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        // עדכון תגובה
        public async Task<Comment?> UpdateAsync(Comment comment)
        {
            var exists = await _context.Comments.AnyAsync(c => c.CommentId == comment.CommentId);
            if (!exists)
                return null;

            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
            return comment;
        }

        // מחיקת תגובה
        public async Task<bool> DeleteAsync(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
                return false;

            _context.Comments.Remove(comment);
            await _context.SaveChangesAsync();
            return true;
        }

        // כל התגובות על טיפ, מהחדשה לישנה (כולל פרטי הכותב)
        public async Task<List<Comment>> GetByTipIdAsync(int tipId)
        {
            return await _context.Comments
                .Include(c => c.User)
                .Where(c => c.TipId == tipId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        // כל התגובות של משתמש
        public async Task<List<Comment>> GetByUserIdAsync(int userId)
        {
            return await _context.Comments
                .Include(c => c.Tip)
                .Where(c => c.UserId == userId)
                .ToListAsync();
        }

        // מספר התגובות על טיפ
        public async Task<int> CountByTipIdAsync(int tipId)
        {
            return await _context.Comments.CountAsync(c => c.TipId == tipId);
        }
    }
}
