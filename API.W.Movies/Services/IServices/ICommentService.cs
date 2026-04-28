using API.W.Movies.DAL.Models.Dtos;

namespace API.W.Movies.Services.IServices
{
    public interface ICommentService
    {
        Task<ICollection<CommentDto>> GetByMovieAsync(int movieId);
        Task<CommentDto> CreateAsync(int userId, int movieId, string content);
        Task<bool> DeleteAsync(int commentId, int requesterUserId, bool requesterIsAdmin);
    }
}
