using pz1API.Models;

namespace pz1API.Interfaces
{
    public interface ISeriesRepository : IRepository<Series>
    {
        Task<IEnumerable<Series>> GetByStatusAsync(string status);
        Task<IEnumerable<Series>> GetByGenreAsync(int genreId);
        Task<IEnumerable<Series>> GetSeriesWithGenreAsync();
        Task<IEnumerable<Series>> GetHighlyRatedAsync(int minRating);
    }
}
