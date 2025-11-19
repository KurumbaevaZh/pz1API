using Microsoft.AspNetCore.Mvc;
using pz1API.Models.DTO;
using pz1API.Services;
using static pz1API.Models.DTO.SeriesDTO;

namespace pz1API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SeriesController : ControllerBase
    {
        private readonly ISeriesService _seriesService;

        public SeriesController(ISeriesService seriesService)
        {
            _seriesService = seriesService;
        }

        /// <summary>
        /// Получить все сериалы
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetSeries()
        {
            var series = await _seriesService.GetAllSeriesAsync();
            return Ok(series);
        }

        /// <summary>
        /// Получить сериал по ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<SeriesDTO>> GetSeries(int id)
        {
            var series = await _seriesService.GetSeriesByIdAsync(id);

            if (series == null)
            {
                return NotFound(new { error = "Сериал не найден", id = id });
            }

            return Ok(series);
        }

        /// <summary>
        /// Создать новый сериал
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<SeriesDTO>> CreateSeries(CreateSeriesDTO createSeriesDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var series = await _seriesService.CreateSeriesAsync(createSeriesDTO);
            return CreatedAtAction(nameof(GetSeries), new { id = series.Id }, series);
        }

        /// <summary>
        /// Обновить сериал
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<SeriesDTO>> UpdateSeries(int id, UpdateSeriesDTO updateSeriesDTO)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { error = "Некорректные данные", details = ModelState });
            }

            var series = await _seriesService.UpdateSeriesAsync(id, updateSeriesDTO);

            if (series == null)
            {
                return NotFound(new { error = "Сериал не найден", id = id });
            }

            return Ok(series);
        }

        /// <summary>
        /// Удалить сериал
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteSeries(int id)
        {
            var result = await _seriesService.DeleteSeriesAsync(id);

            if (!result)
            {
                return NotFound(new { error = "Сериал не найден", id = id });
            }

            return NoContent();
        }

        /// <summary>
        /// Получить сериалы по статусу просмотра
        /// </summary>
        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetSeriesByStatus(string status)
        {
            var series = await _seriesService.GetSeriesByStatusAsync(status);
            return Ok(series);
        }

        /// <summary>
        /// Получить сериалы по жанру
        /// </summary>
        [HttpGet("genre/{genreId}")]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetSeriesByGenre(int genreId)
        {
            var series = await _seriesService.GetSeriesByGenreAsync(genreId);
            return Ok(series);
        }

        /// <summary>
        /// Получить высокооцененные сериалы
        /// </summary>
        [HttpGet("highly-rated")]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetHighlyRatedSeries([FromQuery] int minRating = 8)
        {
            var series = await _seriesService.GetHighlyRatedSeriesAsync(minRating);
            return Ok(series);
        }

        /// <summary>
        /// Получить сериалы для просмотра
        /// </summary>
        [HttpGet("to-watch")]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetSeriesToWatch()
        {
            var series = await _seriesService.GetSeriesToWatchAsync();
            return Ok(series);
        }

        /// <summary>
        /// Получить длинные сериалы
        /// </summary>
        [HttpGet("long-running")]
        public async Task<ActionResult<IEnumerable<SeriesDTO>>> GetLongRunningSeries([FromQuery] int minSeasons = 3)
        {
            var series = await _seriesService.GetLongRunningSeriesAsync(minSeasons);
            return Ok(series);
        }
    }
}
