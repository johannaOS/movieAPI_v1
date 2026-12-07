using Movie.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    internal class ServiceManager(
        IMovieServices movieService,
        IReviewServices reviewService,
        IActorService actorService ) : IServiceManager
    {
        public IMovieServices MovieService => movieService;
        public IReviewServices ReviewService => reviewService;
        public IActorService ActorService => actorService;
    }
}
