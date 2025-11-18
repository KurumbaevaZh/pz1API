using Microsoft.EntityFrameworkCore;
using pz1API.Interfaces;
using pz1API.Models;
using pz1API.Data;


namespace pz1API.Repositories
{
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        public MovieRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Movie>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Where(m => m.Status == status)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetByGenreAsync(int genreId)
        {
            return await _dbSet
                .Where(m => m.GenreId == genreId)
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesWithGenreAsync()
        {
            return await _dbSet
                .Include(m => m.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetHighlyRatedAsync(int minRating)
        {
            return await _dbSet
                .Where(m => m.PersonalRating >= minRating)
                .Include(m => m.Genre)
                .OrderByDescending(m => m.PersonalRating)
                .ToListAsync();
        }
    }
}
