using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class FavoriteService : IFavoriteService
    {
        private readonly IFavoriteRepository _favoriteRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public FavoriteService(
            IFavoriteRepository favoriteRepository,
            IMovieRepository movieRepository,
            IMapper mapper)
        {
            _favoriteRepository = favoriteRepository;
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<MovieDto>> GetFavoritesAsync(int userId)
        {
            var movies = await _favoriteRepository.GetFavoriteMoviesAsync(userId);
            return _mapper.Map<ICollection<MovieDto>>(movies);
        }

        public async Task<bool> AddFavoriteAsync(int userId, int movieId)
        {
            var exists = await _movieRepository.MovieExistsByIdAsync(movieId);
            if (!exists)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{movieId}'");
            }

            return await _favoriteRepository.AddFavoriteAsync(userId, movieId);
        }

        public async Task<bool> RemoveFavoriteAsync(int userId, int movieId)
        {
            var removed = await _favoriteRepository.RemoveFavoriteAsync(userId, movieId);
            if (!removed)
            {
                throw new InvalidOperationException("La película no estaba en tus favoritos.");
            }

            return removed;
        }
    }
}
