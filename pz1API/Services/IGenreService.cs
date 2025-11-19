using pz1API.Models.DTO;
using static pz1API.Models.DTO.GenreDTO;

namespace pz1API.Services
{
    public interface IGenreService
    {
        /// <summary>
        /// Получить все жанры
        /// </summary>
        Task<IEnumerable<GenreDTO>> GetAllGenresAsync();

        /// <summary>
        /// Получить жанр по идентификатору
        /// </summary>
        Task<GenreDTO?> GetGenreByIdAsync(int id);

        /// <summary>
        /// Создать новый жанр
        /// </summary>
        Task<GenreDTO> CreateGenreAsync(CreateGenreDTO createGenreDTO);

        /// <summary>
        /// Обновить существующий жанр
        /// </summary>
        Task<GenreDTO?> UpdateGenreAsync(int id, UpdateGenreDTO updateGenreDTO);

        /// <summary>
        /// Удалить жанр по идентификатору
        /// </summary>
        Task<bool> DeleteGenreAsync(int id);
    }
}
