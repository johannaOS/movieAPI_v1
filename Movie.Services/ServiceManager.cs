using Movie.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class ServiceManager(
        IMovieService movieService,
        IReviewService reviewService,
        IActorService actorService ) : IServiceManager
    {
        public IMovieService MovieService => movieService;
        public IReviewService ReviewService => reviewService;
        public IActorService ActorService => actorService;
    }
}
