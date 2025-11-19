using Microsoft.AspNetCore.Mvc;
using pz1API.Models.DTO;
using pz1API.Services;
using static pz1API.Models.DTO.GenreDTO;

namespace pz1API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController : ControllerBase
    {
        private readonly IGenreService _genreService;

        public GenresController(IGenreService genreService)
        {
            _genreService = genreService;
        }

        /// <summary>
        /// Получить все жанры
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GenreDTO>>> GetGenres()
        {
            var genres = await _genreService.GetAllGenresAsync();
            return Ok(genres);
        }

        /// <summary>
        /// Получить жанр по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<GenreDTO>> GetGenre(int id)
        {
            var genre = await _genreService.GetGenreByIdAsync(id);

            if (genre == null)
            {
                return NotFound(new { error = "Жанр не найден", id = id });
            }

            return Ok(genre);
        }

        /// <summary>
        /// Создать новый жанр
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<GenreDTO>> CreateGenre(CreateGenreDTO createGenreDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var genre = await _genreService.CreateGenreAsync(createGenreDTO);
            return CreatedAtAction(nameof(GetGenre), new { id = genre.Id }, genre);
        }

        /// <summary>
        /// Обновить жанр
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<GenreDTO>> UpdateGenre(int id, UpdateGenreDTO updateGenreDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var genre = await _genreService.UpdateGenreAsync(id, updateGenreDTO);

            if (genre == null)
            {
                return NotFound(new { error = "Жанр не найден", id = id });
            }

            return Ok(genre);
        }

        /// <summary>
        /// Удалить жанр
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteGenre(int id)
        {
            var result = await _genreService.DeleteGenreAsync(id);

            if (!result)
            {
                return NotFound(new { error = "Жанр не найден", id = id });
            }

            return NoContent();
        }
    }
}
