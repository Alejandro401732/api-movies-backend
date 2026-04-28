using API.W.Movies.DAL.Models.Dtos;

namespace API.W.Movies.Services.IServices
{
    public interface IRatingService
    {
        Task<MovieRatingSummaryDto> GetSummaryAsync(int movieId, int? userId);
        Task<MovieRatingSummaryDto> UpsertAsync(int userId, int movieId, int stars);
        Task<bool> DeleteAsync(int userId, int movieId);
    }
}
