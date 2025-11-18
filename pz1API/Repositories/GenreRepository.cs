using Microsoft.EntityFrameworkCore;
using pz1API.Interfaces;
using pz1API.Models;
using pz1API.Data;

namespace pz1API.Repositories
{
    public class GenreRepository : Repository<Genre>, IGenreRepository
    {
        public GenreRepository(ApplicationDbContext context) : base(context) { }

        public async Task<Genre> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(g => g.Name == name);
        }

        public async Task<IEnumerable<Genre>> GetGenresWithContentAsync()
        {
            return await _dbSet
                .Include(g => g.Movies)
                .Include(g => g.Series)
                .ToListAsync();
        }
    }
}
