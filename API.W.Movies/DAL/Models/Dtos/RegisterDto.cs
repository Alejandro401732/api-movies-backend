using System.ComponentModel.DataAnnotations;

namespace API.W.Movies.DAL.Models.Dtos
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "El usuario es obligatorio.")]
        [MinLength(3, ErrorMessage = "Mínimo 3 caracteres.")]
        [MaxLength(50, ErrorMessage = "Máximo 50 caracteres.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "El correo es obligatorio.")]
        [EmailAddress(ErrorMessage = "Correo no válido.")]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [MinLength(6, ErrorMessage = "Mínimo 6 caracteres.")]
        [MaxLength(100)]
        public string Password { get; set; }

        [MaxLength(100)]
        public string? FullName { get; set; }
    }
}
