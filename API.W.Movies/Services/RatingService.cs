using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;

namespace API.W.Movies.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRatingRepository _ratingRepository;
        private readonly IMovieRepository _movieRepository;

        public RatingService(IRatingRepository ratingRepository, IMovieRepository movieRepository)
        {
            _ratingRepository = ratingRepository;
            _movieRepository = movieRepository;
        }

        public async Task<MovieRatingSummaryDto> GetSummaryAsync(int movieId, int? userId)
        {
            var (avg, count) = await _ratingRepository.GetSummaryAsync(movieId);
            int? userStars = null;
            if (userId.HasValue)
            {
                var userRating = await _ratingRepository.GetUserRatingAsync(userId.Value, movieId);
                userStars = userRating?.Stars;
            }

            return new MovieRatingSummaryDto
            {
                Average = Math.Round(avg, 2),
                Count = count,
                UserStars = userStars,
            };
        }

        public async Task<MovieRatingSummaryDto> UpsertAsync(int userId, int movieId, int stars)
        {
            if (stars < 1 || stars > 5)
            {
                throw new InvalidOperationException("La puntuación debe estar entre 1 y 5.");
            }

            var movieExists = await _movieRepository.MovieExistsByIdAsync(movieId);
            if (!movieExists)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{movieId}'");
            }

            var ok = await _ratingRepository.UpsertAsync(new Rating
            {
                UserId = userId,
                MovieId = movieId,
                Stars = stars,
            });

            if (!ok)
            {
                throw new Exception("No fue posible guardar la puntuación.");
            }

            return await GetSummaryAsync(movieId, userId);
        }

        public async Task<bool> DeleteAsync(int userId, int movieId)
        {
            var deleted = await _ratingRepository.DeleteAsync(userId, movieId);
            if (!deleted)
            {
                throw new InvalidOperationException("No tenías una puntuación registrada para esta película.");
            }
            return deleted;
        }
    }
}
