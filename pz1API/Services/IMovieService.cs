using pz1API.Models.DTO;
using static pz1API.Models.DTO.MovieDTO;

namespace pz1API.Services
{
    public interface IMovieService
    {
        /// <summary>
        /// Получить все фильмы с информацией о жанрах
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetAllMoviesAsync();

        /// <summary>
        /// Получить фильм по идентификатору
        /// </summary>
        Task<MovieDTO?> GetMovieByIdAsync(int id);

        /// <summary>
        /// Создать новую запись о фильме
        /// </summary>
        Task<MovieDTO> CreateMovieAsync(CreateMovieDTO createMovieDTO);

        /// <summary>
        /// Обновить информацию о фильме
        /// </summary>
        Task<MovieDTO?> UpdateMovieAsync(int id, UpdateMovieDTO updateMovieDTO);

        /// <summary>
        /// Удалить фильм по идентификатору
        /// </summary>
        Task<bool> DeleteMovieAsync(int id);

        /// <summary>
        /// Получить фильмы по статусу просмотра
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetMoviesByStatusAsync(string status);

        /// <summary>
        /// Получить фильмы по жанру
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetMoviesByGenreAsync(int genreId);

        /// <summary>
        /// Получить высокооцененные фильмы
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetHighlyRatedMoviesAsync(int minRating = 8);

        /// <summary>
        /// Получить фильмы, которые пользователь планирует посмотреть
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetMoviesToWatchAsync();

        /// <summary>
        /// Получить недавно добавленные фильмы
        /// </summary>
        Task<IEnumerable<MovieDTO>> GetRecentMoviesAsync(int count = 10);
    }
}
