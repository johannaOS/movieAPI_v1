using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;
namespace Movie.Data.Repository
{
    public class ReviewRepository(MovieContext context) : IReviewRepository
    {
        public async Task<IEnumerable<Review>> GetByMovieIdAsync(int movieId)
            => await context.Reviews
            .AsNoTracking()
            .Where(r => r.MovieId == movieId)
            .ToListAsync();
        public async Task<Review?> GetAsync(int id)
            => await context.Reviews.FindAsync(id);
        public async Task<int> CountByMovieIdAsync(int movieId)
            => await context.Reviews.CountAsync(r => r.MovieId == movieId);
        public void Add(Review review)
            => context.Reviews.Add(review);
        public void Update(Review review)
            => context.Reviews.Update(review);
        public void Remove(Review review)
            => context.Reviews.Remove(review);
    }
}
