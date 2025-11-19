namespace pz1API.Models.DTO
{
    public class MovieDTO
    {
            public int Id { get; set; }
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int ReleaseYear { get; set; }
            public int Duration { get; set; }
            public string Status { get; set; } = string.Empty;
            public int? PersonalRating { get; set; }
            public string? PersonalReview { get; set; }
            public DateTime? WatchedDate { get; set; }
            public DateTime AddedDate { get; set; }
            public GenreDTO Genre { get; set; } = null!;
        

        public class CreateMovieDTO
        {
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int ReleaseYear { get; set; }
            public int Duration { get; set; }
            public string Status { get; set; } = string.Empty;
            public int? PersonalRating { get; set; }
            public string? PersonalReview { get; set; }
            public DateTime? WatchedDate { get; set; }
            public int GenreId { get; set; }
        }

        public class UpdateMovieDTO
        {
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public int ReleaseYear { get; set; }
            public int Duration { get; set; }
            public string Status { get; set; } = string.Empty;
            public int? PersonalRating { get; set; }
            public string? PersonalReview { get; set; }
            public DateTime? WatchedDate { get; set; }
            public int GenreId { get; set; }
        }
    }
}
