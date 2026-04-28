using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models
{
    public class User : AuditBase
    {
        [Required]
        [MaxLength(50)]
        public string Username { get; set; }

        [Required]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        public string PasswordHash { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }

        [Required]
        [MaxLength(20)]
        public string Role { get; set; } = "User";

        public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();
    }
}
