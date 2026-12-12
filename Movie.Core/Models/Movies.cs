namespace Movie.Core.Models
{
    public class Movies
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public int Duration { get; set; }
        public MovieDetails? Details { get; set; }
        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
        public ICollection<Actor> Actors { get; set; } = new List<Actor>();
    }
}
