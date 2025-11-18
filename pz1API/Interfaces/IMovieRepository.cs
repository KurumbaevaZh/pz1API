using pz1API.Models;

namespace pz1API.Interfaces
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task<IEnumerable<Movie>> GetByStatusAsync(string status);
        Task<IEnumerable<Movie>> GetByGenreAsync(int genreId);
        Task<IEnumerable<Movie>> GetMoviesWithGenreAsync();
        Task<IEnumerable<Movie>> GetHighlyRatedAsync(int minRating);
    }
}
