using Movie.Core.DomainContracts;
using Movie.Data.Repositories;

namespace Movie.Data.Repository
{
    public class UnitOfWork (MovieContext context) : IUnitOfWork
    {
        private IMovieRepository? _movies;
        private IReviewRepository? _reviews;
        private IActorRepository? _actors;
        public IMovieRepository Movies => _movies ??= new MovieRepository(context);
        public IReviewRepository Reviews => _reviews ??= new ReviewRepository(context);
        public IActorRepository Actors => _actors ??= new ActorRepository(context);
        public async Task CompleteAsync()
            => await context.SaveChangesAsync();
    }
}
