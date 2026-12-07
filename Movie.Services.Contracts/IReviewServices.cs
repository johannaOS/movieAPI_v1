using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IReviewServices
    {
        Task<IEnumerable<ReviewDto>> GetByMovieAsync(int movieId);
    }
}
