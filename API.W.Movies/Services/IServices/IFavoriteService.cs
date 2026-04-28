using API.W.Movies.DAL.Models.Dtos;

namespace API.W.Movies.Services.IServices
{
    public interface IFavoriteService
    {
        Task<ICollection<MovieDto>> GetFavoritesAsync(int userId);
        Task<bool> AddFavoriteAsync(int userId, int movieId);
        Task<bool> RemoveFavoriteAsync(int userId, int movieId);
    }
}
