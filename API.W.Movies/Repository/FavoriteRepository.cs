using API.W.Movies.DAL;
using API.W.Movies.DAL.Models;
using API.W.Movies.Repository.IRepository;
using Microsoft.EntityFrameworkCore;

namespace API.W.Movies.Repository
{
    public class FavoriteRepository : IFavoriteRepository
    {
        private readonly ApplicationDbContext _context;

        public FavoriteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ICollection<Movie>> GetFavoriteMoviesAsync(int userId)
        {
            return await _context.UserFavorites
                .AsNoTracking()
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedDate)
                .Include(f => f.Movie)
                    .ThenInclude(m => m!.Category)
                .Select(f => f.Movie!)
                .ToListAsync();
        }

        public async Task<bool> IsFavoriteAsync(int userId, int movieId)
        {
            return await _context.UserFavorites
                .AsNoTracking()
                .AnyAsync(f => f.UserId == userId && f.MovieId == movieId);
        }

        public async Task<bool> AddFavoriteAsync(int userId, int movieId)
        {
            var exists = await _context.UserFavorites
                .AnyAsync(f => f.UserId == userId && f.MovieId == movieId);

            if (exists)
            {
                return true; // idempotente
            }

            await _context.UserFavorites.AddAsync(new UserFavorite
            {
                UserId = userId,
                MovieId = movieId,
                CreatedDate = DateTime.UtcNow,
            });

            return await _context.SaveChangesAsync() >= 0;
        }

        public async Task<bool> RemoveFavoriteAsync(int userId, int movieId)
        {
            var favorite = await _context.UserFavorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.MovieId == movieId);

            if (favorite == null)
            {
                return false;
            }

            _context.UserFavorites.Remove(favorite);
            return await _context.SaveChangesAsync() >= 0;
        }
    }
}
