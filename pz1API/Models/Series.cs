namespace pz1API.Models
{
    public class Series
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = String.Empty;
        public int ReleaseYear { get; set; }
        public int SeasonsCount { get; set; }
        public int EpisodesCount { get; set; }

        public string Status { get; set; } = null!;
        public int? PersonalRating { get; set; }
        public string? PersonalReview { get; set; }
        public DateTime? WatchedDate { get; set; }
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        public int GenreId { get; set; }
        public Genre Genre { get; set; } = null!;

    }
}
