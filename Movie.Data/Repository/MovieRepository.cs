using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repository
{
    public class MovieRepository (MovieContext context): IMovieRepository
    {
        public async Task<IEnumerable<Movies>> GetAllAsync()
            => await context.Movies.AsNoTracking().Include(m => m.Genre).ToListAsync();

        public async Task<Movies?> GetAsync(int id)
            => await context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Details)
                .FirstOrDefaultAsync(m => m.Id == id);
        public async Task<bool> AnyAsync(int id)
            => await context.Movies.AnyAsync(m => m.Id == id);
        public void Add(Movies movie)
            => context.Movies.Add(movie);
        public void Update(Movies movie)
            => context.Movies.Update(movie);
        public void Remove(Movies movie)
            => context.Movies.Remove(movie);
        public async Task<IReadOnlyList<Movies>> GetPagedAsync(int page, int pageSize)
            => await context.Movies
                .AsNoTracking()
                .OrderBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Include(m => m.Genre)
                .Include(m => m.Details)
                .ToListAsync();

        public async Task<int> CountAsync()
            => await context.Movies.CountAsync();

        public async Task<bool> TitleExistsAsync(string title, int? excludeId = null)
    => await context.Movies.AnyAsync(m => m.Title == title && (excludeId == null || m.Id != excludeId));

        public async Task<Movies?> GetWithRelationsAsync(int id)
            => await context.Movies
                .Include(m => m.Genre)
                .Include(m => m.Actors)
                .Include(m => m.Details)
               .FirstOrDefaultAsync(m => m.Id == id);

    }
}
