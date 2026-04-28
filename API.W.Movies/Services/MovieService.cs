using API.W.Movies.DAL.Models;
using API.W.Movies.DAL.Models.Dtos;
using API.W.Movies.Repository.IRepository;
using API.W.Movies.Services.IServices;
using AutoMapper;

namespace API.W.Movies.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IRatingRepository _ratingRepository;
        private readonly ICommentRepository _commentRepository;
        private readonly IMapper _mapper;

        public MovieService(
            IMovieRepository movieRepository,
            ICategoryRepository categoryRepository,
            IRatingRepository ratingRepository,
            ICommentRepository commentRepository,
            IMapper mapper)
        {
            _movieRepository = movieRepository;
            _categoryRepository = categoryRepository;
            _ratingRepository = ratingRepository;
            _commentRepository = commentRepository;
            _mapper = mapper;
        }

        public async Task<ICollection<MovieDto>> GetMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesAsync();
            return await EnrichAsync(movies);
        }

        public async Task<MovieDto> GetMovieAsync(int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);

            if (movie == null)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{id}'");
            }

            var enriched = await EnrichAsync(new[] { movie });
            return enriched.First();
        }

        public async Task<ICollection<MovieDto>> GetMoviesByCategoryAsync(int categoryId)
        {
            var categoryExists = await _categoryRepository.CategoryExistsByIdAsync(categoryId);
            if (!categoryExists)
            {
                throw new InvalidOperationException($"No se encontró la categoría con ID: '{categoryId}'");
            }

            var movies = await _movieRepository.GetMoviesByCategoryAsync(categoryId);
            return await EnrichAsync(movies);
        }

        public async Task<ICollection<MovieDto>> SearchMoviesAsync(string term)
        {
            var movies = await _movieRepository.SearchMoviesAsync(term);
            return await EnrichAsync(movies);
        }

        public async Task<MovieDto> CreateMovieAsync(MovieCreateUpdateDto dto)
        {
            var categoryExists = await _categoryRepository.CategoryExistsByIdAsync(dto.CategoryId);
            if (!categoryExists)
            {
                throw new InvalidOperationException($"No se encontró la categoría con ID: '{dto.CategoryId}'");
            }

            var nameExists = await _movieRepository.MovieExistsByNameAsync(dto.Name);
            if (nameExists)
            {
                throw new InvalidOperationException($"Ya existe una película con el nombre de '{dto.Name}'");
            }

            var movie = _mapper.Map<Movie>(dto);
            var created = await _movieRepository.CreateMovieAsync(movie);

            if (!created)
            {
                throw new Exception("Ocurrió un error al crear la película.");
            }

            var createdMovie = await _movieRepository.GetMovieAsync(movie.Id);
            var enriched = await EnrichAsync(new[] { createdMovie! });
            return enriched.First();
        }

        public async Task<MovieDto> UpdateMovieAsync(MovieCreateUpdateDto dto, int id)
        {
            var movie = await _movieRepository.GetMovieAsync(id);
            if (movie == null)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{id}'");
            }

            var categoryExists = await _categoryRepository.CategoryExistsByIdAsync(dto.CategoryId);
            if (!categoryExists)
            {
                throw new InvalidOperationException($"No se encontró la categoría con ID: '{dto.CategoryId}'");
            }

            _mapper.Map(dto, movie);
            var updated = await _movieRepository.UpdateMovieAsync(movie);

            if (!updated)
            {
                throw new Exception("Ocurrió un error al actualizar la película.");
            }

            var refreshed = await _movieRepository.GetMovieAsync(id);
            var enriched = await EnrichAsync(new[] { refreshed! });
            return enriched.First();
        }

        public async Task<bool> DeleteMovieAsync(int id)
        {
            var exists = await _movieRepository.MovieExistsByIdAsync(id);
            if (!exists)
            {
                throw new InvalidOperationException($"No se encontró la película con ID: '{id}'");
            }

            var deleted = await _movieRepository.DeleteMovieAsync(id);
            if (!deleted)
            {
                throw new Exception("Ocurrió un error al eliminar la película.");
            }

            return deleted;
        }

        private async Task<ICollection<MovieDto>> EnrichAsync(IEnumerable<Movie> movies)
        {
            var list = movies.ToList();
            if (list.Count == 0) return new List<MovieDto>();

            var ids = list.Select(m => m.Id).ToList();
            var ratings = await _ratingRepository.GetSummariesAsync(ids);
            var comments = await _commentRepository.GetCountsByMoviesAsync(ids);

            var dtos = _mapper.Map<ICollection<MovieDto>>(list);
            foreach (var dto in dtos)
            {
                if (ratings.TryGetValue(dto.Id, out var summary))
                {
                    dto.AverageRating = Math.Round(summary.Average, 2);
                    dto.RatingCount = summary.Count;
                }
                dto.CommentCount = comments.TryGetValue(dto.Id, out var cc) ? cc : 0;
            }

            return dtos;
        }
    }
}
