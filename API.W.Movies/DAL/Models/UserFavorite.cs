namespace API.W.Movies.DAL.Models
{
    public class UserFavorite
    {
        public int UserId { get; set; }
        public User? User { get; set; }

        public int MovieId { get; set; }
        public Movie? Movie { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
