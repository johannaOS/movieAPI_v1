using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Services.Contracts;

namespace Movie.Services
{
    public class ReviewService(IUnitOfWork unitOfWork) : IReviewService
    {
        public async Task<IReadOnlyList<ReviewDto>> GetByMovieAsync(int movieId)
        {
            var reviews = await unitOfWork.Reviews.GetByMovieIdAsync(movieId);

            return reviews.Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            }).ToList();
        }

        public async Task<ReviewDto> AddAsync(int movieId, ReviewCreateDto newReviewDto)
        {
            var movieExists = await unitOfWork.Movies.AnyAsync(movieId);
            if (!movieExists)
                throw new NotFoundException(nameof(Movies), movieId);

            var numberOfReviews = await unitOfWork.Reviews.CountByMovieIdAsync(movieId);
            if (numberOfReviews > 9)
                throw new ReviewLimitExceededException();

            //Skapa ny Review objekt som kan sparas i databasen
            var review = new Review
            {
                ReviewerName = newReviewDto.ReviewerName,
                Comment = newReviewDto.Comment,
                Rating = newReviewDto.Rating,
                MovieId = movieId
            };
            //LÄgg till review-objektet i contexten
            unitOfWork.Reviews.Add(review);
            //Uppdatera databasen
            await unitOfWork.CompleteAsync();

            return new ReviewDto
            {
                Id = review.Id,
                ReviewerName = review.ReviewerName,
                Comment = review.Comment,
                Rating = review.Rating
            }; 
        }
    }
}
