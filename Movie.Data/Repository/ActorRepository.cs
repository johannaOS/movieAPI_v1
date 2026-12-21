using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
    public class ActorRepository(MovieContext context) : IActorRepository
    {
        public async Task<IEnumerable<Actor>> GetAllAsync()
            => await context.Actors.AsNoTracking().ToListAsync();

        public async Task<Actor?> GetAsync(int id)
            => await context.Actors.FindAsync(id);

        public async Task<bool> AnyAsync(int id)
            => await context.Actors.AnyAsync(a => a.Id == id);

        public void Add(Actor actor)
            => context.Actors.Add(actor);

        public void Update(Actor actor)
            => context.Actors.Update(actor);

        public void Remove(Actor actor)
            => context.Actors.Remove(actor);
    }
}