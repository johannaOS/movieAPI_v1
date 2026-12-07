using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IReviewServices
    {
        Task<IReadOnlyList<ReviewDto>> GetByMovieAsync(int movieId);
    }
}
