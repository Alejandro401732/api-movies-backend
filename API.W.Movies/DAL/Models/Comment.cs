using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models
{
    public class Comment : AuditBase
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Content { get; set; }
    }
}
