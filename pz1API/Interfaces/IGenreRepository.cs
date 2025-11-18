using pz1API.Models;

namespace pz1API.Interfaces
{
    public interface IGenreRepository : IRepository<Genre>
    {
        Task<Genre> GetByNameAsync(string name);
        Task<IEnumerable<Genre>> GetGenresWithContentAsync();
    }
}
