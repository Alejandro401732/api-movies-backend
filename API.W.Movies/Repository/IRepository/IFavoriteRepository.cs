using API.W.Movies.DAL.Models;

namespace API.W.Movies.Repository.IRepository
{
    public interface IFavoriteRepository
    {
        Task<ICollection<Movie>> GetFavoriteMoviesAsync(int userId);
        Task<bool> IsFavoriteAsync(int userId, int movieId);
        Task<bool> AddFavoriteAsync(int userId, int movieId);
        Task<bool> RemoveFavoriteAsync(int userId, int movieId);
    }
}
