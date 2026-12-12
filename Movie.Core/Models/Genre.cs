namespace Movie.Core.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public ICollection<Movies> Movies { get; set; } = new List<Movies>();
    }
}