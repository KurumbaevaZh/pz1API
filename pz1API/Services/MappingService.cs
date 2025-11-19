using pz1API.Models.DTO;
using pz1API.Models;
using static pz1API.Models.DTO.GenreDTO;
using static pz1API.Models.DTO.MovieDTO;
using static pz1API.Models.DTO.SeriesDTO;

namespace pz1API.Services
{
    public class MappingService
    {
        /// <summary>
        /// Преобразовать Genre в GenreDTO
        /// </summary>
        public GenreDTO MapToGenreDTO(Genre genre)
        {
            return new GenreDTO
            {
                Id = genre.Id,
                Name = genre.Name,
                Description = genre.Description
            };
        }

        /// <summary>
        /// Преобразовать коллекцию Genre в коллекцию GenreDTO
        /// </summary>
        public IEnumerable<GenreDTO> MapToGenreDTOs(IEnumerable<Genre> genres)
        {
            return genres.Select(MapToGenreDTO);
        }

        /// <summary>
        /// Преобразовать CreateGenreDTO в Genre
        /// </summary>
        public Genre MapToGenre(CreateGenreDTO createGenreDTO)
        {
            return new Genre
            {
                Name = createGenreDTO.Name,
                Description = createGenreDTO.Description
            };
        }

        /// <summary>
        /// Преобразовать UpdateGenreDTO в существующий Genre
        /// </summary>
        public void MapToGenre(UpdateGenreDTO updateGenreDTO, Genre genre)
        {
            genre.Name = updateGenreDTO.Name;
            genre.Description = updateGenreDTO.Description;
        }

        /// <summary>
        /// Преобразовать Movie в MovieDTO
        /// </summary>
        public MovieDTO MapToMovieDTO(Movie movie)
        {
            return new MovieDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                Duration = movie.Duration,
                Status = movie.Status,
                PersonalRating = movie.PersonalRating,
                PersonalReview = movie.PersonalReview,
                WatchedDate = movie.WatchedDate,
                AddedDate = movie.AddedDate,
                Genre = movie.Genre != null ? MapToGenreDTO(movie.Genre) : null!
            };
        }

        /// <summary>
        /// Преобразовать коллекцию Movie в коллекцию MovieDTO
        /// </summary>
        public IEnumerable<MovieDTO> MapToMovieDTOs(IEnumerable<Movie> movies)
        {
            return movies.Select(MapToMovieDTO);
        }

        /// <summary>
        /// Преобразовать CreateMovieDTO в Movie
        /// </summary>
        public Movie MapToMovie(CreateMovieDTO createMovieDTO)
        {
            return new Movie
            {
                Title = createMovieDTO.Title,
                Description = createMovieDTO.Description,
                ReleaseYear = createMovieDTO.ReleaseYear,
                Duration = createMovieDTO.Duration,
                Status = createMovieDTO.Status,
                PersonalRating = createMovieDTO.PersonalRating,
                PersonalReview = createMovieDTO.PersonalReview,
                WatchedDate = createMovieDTO.WatchedDate,
                AddedDate = DateTime.UtcNow,
                GenreId = createMovieDTO.GenreId
            };
        }

        /// <summary>
        /// Преобразовать UpdateMovieDTO в существующий Movie
        /// </summary>
        public void MapToMovie(UpdateMovieDTO updateMovieDTO, Movie movie)
        {
            movie.Title = updateMovieDTO.Title;
            movie.Description = updateMovieDTO.Description;
            movie.ReleaseYear = updateMovieDTO.ReleaseYear;
            movie.Duration = updateMovieDTO.Duration;
            movie.Status = updateMovieDTO.Status;
            movie.PersonalRating = updateMovieDTO.PersonalRating;
            movie.PersonalReview = updateMovieDTO.PersonalReview;
            movie.WatchedDate = updateMovieDTO.WatchedDate;
            movie.GenreId = updateMovieDTO.GenreId;
        }

        /// <summary>
        /// Преобразовать Series в SeriesDTO
        /// </summary>
        public SeriesDTO MapToSeriesDTO(Series series)
        {
            return new SeriesDTO
            {
                Id = series.Id,
                Title = series.Title,
                Description = series.Description,
                ReleaseYear = series.ReleaseYear,
                SeasonsCount = series.SeasonsCount,
                EpisodesCount = series.EpisodesCount,
                Status = series.Status,
                PersonalRating = series.PersonalRating,
                PersonalReview = series.PersonalReview,
                WatchedDate = series.WatchedDate,
                AddedDate = series.AddedDate,
                Genre = series.Genre != null ? MapToGenreDTO(series.Genre) : null!
            };
        }

        /// <summary>
        /// Преобразовать коллекцию Series в коллекцию SeriesDTO
        /// </summary>
        public IEnumerable<SeriesDTO> MapToSeriesDTOs(IEnumerable<Series> series)
        {
            return series.Select(MapToSeriesDTO);
        }

        /// <summary>
        /// Преобразовать CreateSeriesDTO в Series
        /// </summary>
        public Series MapToSeries(CreateSeriesDTO createSeriesDTO)
        {
            return new Series
            {
                Title = createSeriesDTO.Title,
                Description = createSeriesDTO.Description,
                ReleaseYear = createSeriesDTO.ReleaseYear,
                SeasonsCount = createSeriesDTO.SeasonsCount,
                EpisodesCount = createSeriesDTO.EpisodesCount,
                Status = createSeriesDTO.Status,
                PersonalRating = createSeriesDTO.PersonalRating,
                PersonalReview = createSeriesDTO.PersonalReview,
                WatchedDate = createSeriesDTO.WatchedDate,
                AddedDate = DateTime.UtcNow,
                GenreId = createSeriesDTO.GenreId
            };
        }

        /// <summary>
        /// Преобразовать UpdateSeriesDTO в существующий Series
        /// </summary>
        public void MapToSeries(UpdateSeriesDTO updateSeriesDTO, Series series)
        {
            series.Title = updateSeriesDTO.Title;
            series.Description = updateSeriesDTO.Description;
            series.ReleaseYear = updateSeriesDTO.ReleaseYear;
            series.SeasonsCount = updateSeriesDTO.SeasonsCount;
            series.EpisodesCount = updateSeriesDTO.EpisodesCount;
            series.Status = updateSeriesDTO.Status;
            series.PersonalRating = updateSeriesDTO.PersonalRating;
            series.PersonalReview = updateSeriesDTO.PersonalReview;
            series.WatchedDate = updateSeriesDTO.WatchedDate;
            series.GenreId = updateSeriesDTO.GenreId;
        }
    }
}
