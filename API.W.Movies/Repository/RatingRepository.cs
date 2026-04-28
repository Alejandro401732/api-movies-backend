using API.W.Movies.DAL;
using API.W.Movies.DAL.Models;
using API.W.Movies.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.Repository
{
    public class RatingRepository : IRatingRepository
    {
        private readonly ApplicationDbContext _context;

        public RatingRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Rating?> GetUserRatingAsync(int userId, int movieId)
        {
            return await _context.Ratings
                .AsNoTracking()
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        }

        public async Task<(double Average, int Count)> GetSummaryAsync(int movieId)
        {
            var query = _context.Ratings.AsNoTracking().Where(r => r.MovieId == movieId);
            var count = await query.CountAsync();
            var avg = count == 0 ? 0 : await query.AverageAsync(r => (double)r.Stars);
            return (avg, count);
        }

        public async Task<IDictionary<int, (double Average, int Count)>> GetSummariesAsync(IEnumerable<int> movieIds)
        {
            var ids = movieIds.Distinct().ToList();
            var raw = await _context.Ratings
                .AsNoTracking()
                .Where(r => ids.Contains(r.MovieId))
                .GroupBy(r => r.MovieId)
                .Select(g => new { MovieId = g.Key, Average = g.Average(r => (double)r.Stars), Count = g.Count() })
                .ToListAsync();

            return raw.ToDictionary(x => x.MovieId, x => (x.Average, x.Count));
        }

        public async Task<bool> UpsertAsync(Rating rating)
        {
            var existing = await _context.Ratings
                .FirstOrDefaultAsync(r => r.UserId == rating.UserId && r.MovieId == rating.MovieId);

            if (existing == null)
            {
                rating.CreatedDate = DateTime.UtcNow;
                await _context.Ratings.AddAsync(rating);
            }
            else
            {
                existing.Stars = rating.Stars;
                existing.ModifiedDate = DateTime.UtcNow;
                _context.Ratings.Update(existing);
            }

            return await _context.SaveChangesAsync() >= 0;
        }

        public async Task<bool> DeleteAsync(int userId, int movieId)
        {
            var rating = await _context.Ratings
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
            if (rating == null) return false;

            _context.Ratings.Remove(rating);
            return await _context.SaveChangesAsync() >= 0;
        }
    }
}
