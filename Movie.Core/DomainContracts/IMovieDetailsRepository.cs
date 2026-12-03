using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
    public interface IMovieDetailsRepository
    {
        Task <MovieDetails?> GetByMovieIdAsync (int movieId);
        void Update(MovieDetails movieDetails);
    }
}
