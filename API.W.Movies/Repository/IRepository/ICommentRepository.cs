using API.W.Movies.DAL.Models;

namespace API.W.Movies.Repository.IRepository
{
    public interface ICommentRepository
    {
        Task<ICollection<Comment>> GetByMovieAsync(int movieId);
        Task<Comment?> GetByIdAsync(int id);
        Task<IDictionary<int, int>> GetCountsByMoviesAsync(IEnumerable<int> movieIds);
        Task<bool> CreateAsync(Comment comment);
        Task<bool> DeleteAsync(int id);
    }
}
