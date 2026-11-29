using DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class RatingsRepository : IRatingsRepository
    {
        private readonly TipTopDbContext _context;

        public RatingsRepository(TipTopDbContext context)
        {
            _context = context;
        }

        public async Task<Rating?> GetByIdAsync(int id)
        {
            return await _context.Set<Rating>()
                .Include(r => r.Tip)
                .FirstOrDefaultAsync(r => r.RatingId == id);
        }

        public async Task<List<Rating>> GetAllAsync()
        {
            return await _context.Set<Rating>()
                .Include(r => r.Tip)
                .ToListAsync();
        }

        public async Task<Rating> AddAsync(Rating rating)
        {
            await _context.Set<Rating>().AddAsync(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        public async Task<Rating?> UpdateAsync(Rating rating)
        {
            var exists = await _context.Set<Rating>()
                .AnyAsync(r => r.RatingId == rating.RatingId);
            if (!exists) return null;

            _context.Set<Rating>().Update(rating);
            await _context.SaveChangesAsync();
            return rating;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var rating = await _context.Set<Rating>().FindAsync(id);
            if (rating == null) return false;

            _context.Set<Rating>().Remove(rating);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Rating>> GetByTipIdAsync(int tipId)
        {
            return await _context.Set<Rating>()
                .Where(r => r.TipId == tipId)
                .ToListAsync();
        }

        public async Task<double> GetAverageByTipIdAsync(int tipId)
        {
            var average = await _context.Set<Rating>()
                .Where(r => r.TipId == tipId)
                .Select(r => (double?)r.Score)
                .AverageAsync();

            return average ?? 0;
        }

        public async Task<int> CountByTipIdAsync(int tipId)
        {
            return await _context.Set<Rating>()
                .CountAsync(r => r.TipId == tipId);
        }
    }
}