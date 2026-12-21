using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services.Contracts
{
    public interface IServiceManager
    {
        IMovieService MovieService { get; }
        IReviewService ReviewService { get; }
        IActorService ActorService { get; }
    }
}
