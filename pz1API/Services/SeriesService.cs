using pz1API.Interfaces;
using pz1API.Models.DTO;
using static pz1API.Models.DTO.SeriesDTO;

namespace pz1API.Services
{
    public class SeriesService : ISeriesService
    {
        private readonly ISeriesRepository _seriesRepository;
        private readonly MappingService _mappingService;

        public SeriesService(ISeriesRepository seriesRepository, MappingService mappingService)
        {
            _seriesRepository = seriesRepository;
            _mappingService = mappingService;
        }

        /// <summary>
        /// Получить все сериалы с информацией о жанрах
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetAllSeriesAsync()
        {
            var series = await _seriesRepository.GetSeriesWithGenreAsync();
            return _mappingService.MapToSeriesDTOs(series);
        }

        /// <summary>
        /// Получить сериал по идентификатору
        /// </summary>
        public async Task<SeriesDTO?> GetSeriesByIdAsync(int id)
        {
            var series = await _seriesRepository.GetByIdAsync(id);
            return series == null ? null : _mappingService.MapToSeriesDTO(series);
        }

        /// <summary>
        /// Создать новую запись о сериале
        /// </summary>
        public async Task<SeriesDTO> CreateSeriesAsync(CreateSeriesDTO createSeriesDTO)
        {
            var series = _mappingService.MapToSeries(createSeriesDTO);
            var createdSeries = await _seriesRepository.AddAsync(series);
            return _mappingService.MapToSeriesDTO(createdSeries);
        }

        /// <summary>
        /// Обновить информацию о сериале
        /// </summary>
        public async Task<SeriesDTO?> UpdateSeriesAsync(int id, UpdateSeriesDTO updateSeriesDTO)
        {
            var existingSeries = await _seriesRepository.GetByIdAsync(id);
            if (existingSeries == null) return null;

            _mappingService.MapToSeries(updateSeriesDTO, existingSeries);
            var updatedSeries = await _seriesRepository.UpdateAsync(existingSeries);
            return _mappingService.MapToSeriesDTO(updatedSeries);
        }

        /// <summary>
        /// Удалить сериал по идентификатору
        /// </summary>
        public async Task<bool> DeleteSeriesAsync(int id)
        {
            return await _seriesRepository.DeleteAsync(id);
        }

        /// <summary>
        /// Получить сериалы по статусу просмотра
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetSeriesByStatusAsync(string status)
        {
            var series = await _seriesRepository.GetByStatusAsync(status);
            return _mappingService.MapToSeriesDTOs(series);
        }

        /// <summary>
        /// Получить сериалы по жанру
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetSeriesByGenreAsync(int genreId)
        {
            var series = await _seriesRepository.GetByGenreAsync(genreId);
            return _mappingService.MapToSeriesDTOs(series);
        }

        /// <summary>
        /// Получить высокооцененные сериалы
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetHighlyRatedSeriesAsync(int minRating = 8)
        {
            var series = await _seriesRepository.GetHighlyRatedAsync(minRating);
            return _mappingService.MapToSeriesDTOs(series);
        }

        /// <summary>
        /// Получить сериалы, которые пользователь планирует посмотреть
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetSeriesToWatchAsync()
        {
            var series = await _seriesRepository.GetByStatusAsync("WantToWatch");
            return _mappingService.MapToSeriesDTOs(series);
        }

        /// <summary>
        /// Получить сериалы с большим количеством сезонов
        /// </summary>
        public async Task<IEnumerable<SeriesDTO>> GetLongRunningSeriesAsync(int minSeasons = 3)
        {
            var series = await _seriesRepository.GetSeriesWithGenreAsync();
            return _mappingService.MapToSeriesDTOs(series
                .Where(s => s.SeasonsCount >= minSeasons)
                .OrderByDescending(s => s.SeasonsCount));
        }
    }
}
