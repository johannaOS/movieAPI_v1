using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
    public interface IReviewRepository
    {
        Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId);
        Task<Review?> GetAsync(int id);
        Task<int> CountByMovieIdAsync(int movieId);
        void Add(Review review);
        void Update(Review review);
        void Remove(Review review);
    }
}
