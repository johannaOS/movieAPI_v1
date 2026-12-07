using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Text;


namespace Movie.Services
{
    public class ReviewServices(IUnitOfWork unitOfWork) : IReviewServices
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
    }
}
