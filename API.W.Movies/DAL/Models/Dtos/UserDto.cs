namespace API.W.Movies.DAL.Models.Dtos
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string? FullName { get; set; }
        public string Role { get; set; } = "User";
    }
}
