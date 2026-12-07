using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services.Contracts
{
    public interface IServiceManager
    {
        IMovieServices MovieService { get; }
        IReviewServices ReviewService { get; }
        IActorService ActorService { get; }
    }
}
