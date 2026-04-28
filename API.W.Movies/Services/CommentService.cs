using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IMovieRepository _movieRepository;
        private readonly IMapper _mapper;

        public CommentService(
            ICommentRepository commentRepository,
            IMovieRepository movieRepository,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _movieRepository = movieRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<CommentDto>> GetByMovieAsync(int movieId)
        {
            var comments = await _commentRepository.GetByMovieAsync(movieId);
            return _mapper.Map<ICollection<CommentDto>>(comments);
        }

        public async Task<CommentDto> CreateAsync(int userId, int movieId, string content)
        {
            var movieExists = await _movieRepository.MovieExistsByIdAsync(movieId);
            if (!movieExists)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{movieId}'");
            }

            var comment = new Comment
            {
                UserId = userId,
                MovieId = movieId,
                Content = content.Trim(),
            };

            var ok = await _commentRepository.CreateAsync(comment);
            if (!ok)
            {
                throw new Exception("No fue posible crear el comentario.");
            }

            var saved = await _commentRepository.GetByIdAsync(comment.Id);
            return _mapper.Map<CommentDto>(saved);
        }

        public async Task<bool> DeleteAsync(int commentId, int requesterUserId, bool requesterIsAdmin)
        {
            var comment = await _commentRepository.GetByIdAsync(commentId);
            if (comment == null)
            {
                throw new InvalidOperationException("No se encontró el comentario.");
            }

            if (!requesterIsAdmin && comment.UserId != requesterUserId)
            {
                throw new UnauthorizedAccessException("No puedes eliminar comentarios de otros usuarios.");
            }

            var deleted = await _commentRepository.DeleteAsync(commentId);
            if (!deleted)
            {
                throw new Exception("No fue posible eliminar el comentario.");
            }

            return deleted;
        }
    }
}
