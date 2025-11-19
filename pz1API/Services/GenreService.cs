using pz1API.Interfaces;
using pz1API.Models.DTO;
using static pz1API.Models.DTO.GenreDTO;

namespace pz1API.Services
{
    public class GenreService : IGenreService
    {
        private readonly IGenreRepository _genreRepository;
        private readonly MappingService _mappingService;

        public GenreService(IGenreRepository genreRepository, MappingService mappingService)
        {
            _genreRepository = genreRepository;
            _mappingService = mappingService;
        }

        /// <summary>
        /// Получить все жанры
        /// </summary>
        public async Task<IEnumerable<GenreDTO>> GetAllGenresAsync()
        {
            var genres = await _genreRepository.GetAllAsync();
            return _mappingService.MapToGenreDTOs(genres);
        }

        /// <summary>Ф
        /// Получить жанр по идентификатору
        /// </summary>
        public async Task<GenreDTO?> GetGenreByIdAsync(int id)
        {
            var genre = await _genreRepository.GetByIdAsync(id);
            return genre == null ? null : _mappingService.MapToGenreDTO(genre);
        }

        /// <summary>
        /// Создать новый жанр
        /// </summary>
        public async Task<GenreDTO> CreateGenreAsync(CreateGenreDTO createGenreDTO)
        {
            var genre = _mappingService.MapToGenre(createGenreDTO);
            var createdGenre = await _genreRepository.AddAsync(genre);
            return _mappingService.MapToGenreDTO(createdGenre);
        }

        /// <summary>
        /// Обновить существующий жанр
        /// </summary>
        public async Task<GenreDTO?> UpdateGenreAsync(int id, UpdateGenreDTO updateGenreDTO)
        {
            var existingGenre = await _genreRepository.GetByIdAsync(id);
            if (existingGenre == null) return null;

            _mappingService.MapToGenre(updateGenreDTO, existingGenre);
            var updatedGenre = await _genreRepository.UpdateAsync(existingGenre);
            return _mappingService.MapToGenreDTO(updatedGenre);
        }

        /// <summary>
        /// Удалить жанр по идентификатору
        /// </summary>
        public async Task<bool> DeleteGenreAsync(int id)
        {
            return await _genreRepository.DeleteAsync(id);
        }
    }
}
