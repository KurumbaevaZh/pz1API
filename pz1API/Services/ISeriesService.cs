using pz1API.Models.DTO;
using static pz1API.Models.DTO.SeriesDTO;

namespace pz1API.Services
{
    public interface ISeriesService
    {
        /// <summary>
        /// Получить все сериалы с информацией о жанрах
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetAllSeriesAsync();

        /// <summary>
        /// Получить сериал по идентификатору
        /// </summary>
        Task<SeriesDTO?> GetSeriesByIdAsync(int id);

        /// <summary>
        /// Создать новую запись о сериале
        /// </summary>
        Task<SeriesDTO> CreateSeriesAsync(CreateSeriesDTO createSeriesDTO);

        /// <summary>
        /// Обновить информацию о сериале
        /// </summary>
        Task<SeriesDTO?> UpdateSeriesAsync(int id, UpdateSeriesDTO updateSeriesDTO);

        /// <summary>
        /// Удалить сериал по идентификатору
        /// </summary>
        Task<bool> DeleteSeriesAsync(int id);

        /// <summary>
        /// Получить сериалы по статусу просмотра
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetSeriesByStatusAsync(string status);

        /// <summary>
        /// Получить сериалы по жанру
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetSeriesByGenreAsync(int genreId);

        /// <summary>
        /// Получить высокооцененные сериалы
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetHighlyRatedSeriesAsync(int minRating = 8);

        /// <summary>
        /// Получить сериалы, которые пользователь планирует посмотреть
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetSeriesToWatchAsync();

        /// <summary>
        /// Получить сериалы с большим количеством сезонов
        /// </summary>
        Task<IEnumerable<SeriesDTO>> GetLongRunningSeriesAsync(int minSeasons = 3);

    }
}
