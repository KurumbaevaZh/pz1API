using pz1API.Interfaces;
using pz1API.Models.DTO;
using static pz1API.Models.DTO.MovieDTO;

namespace pz1API.Services
{
    public class MovieService : IMovieService
    {
        private readonly IMovieRepository _movieRepository;
        private readonly MappingService _mappingService;

        public MovieService(IMovieRepository movieRepository, MappingService mappingService)
        {
            _movieRepository = movieRepository;
            _mappingService = mappingService;
        }

        /// <summary>
        /// Получить все фильмы с информацией о жанрах
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetAllMoviesAsync()
        {
            var movies = await _movieRepository.GetMoviesWithGenreAsync();
            return _mappingService.MapToMovieDTOs(movies);
        }

        /// <summary>
        /// Получить фильм по идентификатору
        /// </summary>
        public async Task<MovieDTO?> GetMovieByIdAsync(int id)
        {
            var movie = await _movieRepository.GetByIdAsync(id);
            return movie == null ? null : _mappingService.MapToMovieDTO(movie);
        }

        /// <summary>
        /// Создать новую запись о фильме
        /// </summary>
        public async Task<MovieDTO> CreateMovieAsync(CreateMovieDTO createMovieDTO)
        {
            var movie = _mappingService.MapToMovie(createMovieDTO);
            var createdMovie = await _movieRepository.AddAsync(movie);
            return _mappingService.MapToMovieDTO(createdMovie);
        }

        /// <summary>
        /// Обновить информацию о фильме
        /// </summary>
        public async Task<MovieDTO?> UpdateMovieAsync(int id, UpdateMovieDTO updateMovieDTO)
        {
            var existingMovie = await _movieRepository.GetByIdAsync(id);
            if (existingMovie == null) return null;

            _mappingService.MapToMovie(updateMovieDTO, existingMovie);
            var updatedMovie = await _movieRepository.UpdateAsync(existingMovie);
            return _mappingService.MapToMovieDTO(updatedMovie);
        }

        /// <summary>
        /// Удалить фильм по идентификатору
        /// </summary>
        public async Task<bool> DeleteMovieAsync(int id)
        {
            return await _movieRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Получить фильмы по статусу просмотра
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetMoviesByStatusAsync(string status)
        {
            var movies = await _movieRepository.GetByStatusAsync(status);
            return _mappingService.MapToMovieDTOs(movies);
        }

        /// <summary>
        /// Получить фильмы по жанру
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetMoviesByGenreAsync(int genreId)
        {
            var movies = await _movieRepository.GetByGenreAsync(genreId);
            return _mappingService.MapToMovieDTOs(movies);
        }

        /// <summary>
        /// Получить высокооцененные фильмы
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetHighlyRatedMoviesAsync(int minRating = 8)
        {
            var movies = await _movieRepository.GetHighlyRatedAsync(minRating);
            return _mappingService.MapToMovieDTOs(movies);
        }

        /// <summary>
        /// Получить фильмы, которые пользователь планирует посмотреть
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetMoviesToWatchAsync()
        {
            var movies = await _movieRepository.GetByStatusAsync("WantToWatch");
            return _mappingService.MapToMovieDTOs(movies);
        }

        /// <summary>
        /// Получить недавно добавленные фильмы
        /// </summary>
        public async Task<IEnumerable<MovieDTO>> GetRecentMoviesAsync(int count = 10)
        {
            var movies = await _movieRepository.GetMoviesWithGenreAsync();
            return _mappingService.MapToMovieDTOs(movies
                .OrderByDescending(m => m.AddedDate)
                .Take(count));
        }

    }
}
