namespace pz1API.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Description { get; set; } = String.Empty;

        public List<Movie> Movies { get; set; } = new();
        public List<Series> Series { get; set; } = new();
    }
}
