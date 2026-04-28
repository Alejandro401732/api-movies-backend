using API.W.Movies.DAL.Models;

namespace API.W.Movies.Repository.IRepository
{
    public interface IRatingRepository
    {
        Task<Rating?> GetUserRatingAsync(int userId, int movieId);
        Task<(double Average, int Count)> GetSummaryAsync(int movieId);
        Task<IDictionary<int, (double Average, int Count)>> GetSummariesAsync(IEnumerable<int> movieIds);
        Task<bool> UpsertAsync(Rating rating);
        Task<bool> DeleteAsync(int userId, int movieId);
    }
}
