using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
    public class GenreRepository(MovieContext context) : IGenreRepository
    {
        public async Task<IReadOnlyList<Genre>> GetAllAsync()
            => await context.Genres.AsNoTracking().ToListAsync();

        public async Task<Genre?> GetAsync(int id)
            => await context.Genres.FindAsync(id);
    }
}