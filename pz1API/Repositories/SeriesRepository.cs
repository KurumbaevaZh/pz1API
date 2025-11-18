using Microsoft.EntityFrameworkCore;
using pz1API.Interfaces;
using pz1API.Models;
using pz1API.Data;

namespace pz1API.Repositories
{
    public class SeriesRepository : Repository<Series>, ISeriesRepository
    {
        public SeriesRepository(ApplicationDbContext context) : base(context) { }

        public async Task<IEnumerable<Series>> GetByStatusAsync(string status)
        {
            return await _dbSet
                .Where(s => s.Status == status)
                .Include(s => s.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Series>> GetByGenreAsync(int genreId)
        {
            return await _dbSet
                .Where(s => s.GenreId == genreId)
                .Include(s => s.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Series>> GetSeriesWithGenreAsync()
        {
            return await _dbSet
                .Include(s => s.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Series>> GetHighlyRatedAsync(int minRating)
        {
            return await _dbSet
                .Where(s => s.PersonalRating >= minRating)
                .Include(s => s.Genre)
                .OrderByDescending(s => s.PersonalRating)
                .ToListAsync();
        }
    }
}
