using API.W.Movies.DAL;
using API.W.Movies.DAL.Models;
using API.W.Movies.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly ApplicationDbContext _context;

        public CommentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Comment>> GetByMovieAsync(int movieId)
        {
            return await _context.Comments
                .AsNoTracking()
                .Include(c => c.User)
                .Where(c => c.MovieId == movieId)
                .OrderByDescending(c => c.CreatedDate)
                .ToListAsync();
        }

        public async Task<Comment?> GetByIdAsync(int id)
        {
            return await _context.Comments
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IDictionary<int, int>> GetCountsByMoviesAsync(IEnumerable<int> movieIds)
        {
            var ids = movieIds.Distinct().ToList();
            return await _context.Comments
                .AsNoTracking()
                .Where(c => ids.Contains(c.MovieId))
                .GroupBy(c => c.MovieId)
                .Select(g => new { MovieId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.MovieId, x => x.Count);
        }

        public async Task<bool> CreateAsync(Comment comment)
        {
            comment.CreatedDate = DateTime.UtcNow;
            await _context.Comments.AddAsync(comment);
            return await _context.SaveChangesAsync() >= 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var comment = await _context.Comments.FirstOrDefaultAsync(c => c.Id == id);
            if (comment == null) return false;

            _context.Comments.Remove(comment);
            return await _context.SaveChangesAsync() >= 0;
        }
    }
}
