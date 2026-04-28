using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models.Dtos
{
    public class RatingDto
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public int MovieId { get; set; }
        public int Stars { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class RatingUpsertDto
    {
        [Range(1, 5, ErrorMessage = "La puntuación debe estar entre 1 y 5.")]
        public int Stars { get; set; }
    }

    public class MovieRatingSummaryDto
    {
        public double Average { get; set; }
        public int Count { get; set; }
        public int? UserStars { get; set; }
    }
}
