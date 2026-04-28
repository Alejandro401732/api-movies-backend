using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models.Dtos
{
    public class CommentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Username { get; set; }
        public string? UserFullName { get; set; }
        public int MovieId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }

    public class CommentCreateDto
    {
        [Required(ErrorMessage = "El contenido es obligatorio.")]
        [MinLength(1)]
        [MaxLength(1000, ErrorMessage = "Máximo 1000 caracteres.")]
        public string Content { get; set; }
    }
}
