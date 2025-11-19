using Microsoft.AspNetCore.Mvc;
using pz1API.Models.DTO;
using pz1API.Services;
using static pz1API.Models.DTO.MovieDTO;

namespace pz1API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        /// <summary>
        /// Получить все фильмы
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMovies()
        {
            var movies = await _movieService.GetAllMoviesAsync();
            return Ok(movies);
        }

        /// <summary>
        /// Получить фильм по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDTO>> GetMovie(int id)
        {
            var movie = await _movieService.GetMovieByIdAsync(id);

            if (movie == null)
            {
                return NotFound(new { error = "Фильм не найден", id = id });
            }

            return Ok(movie);
        }

        /// <summary>
        /// Создать новый фильм
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<MovieDTO>> CreateMovie(CreateMovieDTO createMovieDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var movie = await _movieService.CreateMovieAsync(createMovieDTO);
            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie);
        }

        /// <summary>
        /// Обновить фильм
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<MovieDTO>> UpdateMovie(int id, UpdateMovieDTO updateMovieDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var movie = await _movieService.UpdateMovieAsync(id, updateMovieDTO);

            if (movie == null)
            {
                return NotFound(new { error = "Фильм не найден", id = id });
            }

            return Ok(movie);
        }

        /// <summary>
        /// Удалить фильм
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteMovie(int id)
        {
            var result = await _movieService.DeleteMovieAsync(id);

            if (!result)
            {
                return NotFound(new { error = "Фильм не найден", id = id });
            }

            return NoContent();
        }

        /// <summary>
        /// Получить фильмы по статусу просмотра
        /// </summary>
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMoviesByStatus(string status)
        {
            var movies = await _movieService.GetMoviesByStatusAsync(status);
            return Ok(movies);
        }

        /// <summary>
        /// Получить фильмы по жанру
        /// </summary>
        [HttpGet("genre/{genreId}")]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMoviesByGenre(int genreId)
        {
            var movies = await _movieService.GetMoviesByGenreAsync(genreId);
            return Ok(movies);
        }

        /// <summary>
        /// Получить высокооцененные фильмы
        /// </summary>
        [HttpGet("highly-rated")]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetHighlyRatedMovies([FromQuery] int minRating = 8)
        {
            var movies = await _movieService.GetHighlyRatedMoviesAsync(minRating);
            return Ok(movies);
        }

        /// <summary>
        /// Получить фильмы для просмотра
        /// </summary>
        [HttpGet("to-watch")]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetMoviesToWatch()
        {
            var movies = await _movieService.GetMoviesToWatchAsync();
            return Ok(movies);
        }

        /// <summary>
        /// Получить недавно добавленные фильмы
        /// </summary>
        [HttpGet("recent")]
        public async Task<ActionResult<IEnumerable<MovieDTO>>> GetRecentMovies([FromQuery] int count = 10)
        {
            var movies = await _movieService.GetRecentMoviesAsync(count);
            return Ok(movies);
        }
    }
}
