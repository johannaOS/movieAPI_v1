using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IReviewService
    {
        Task<IReadOnlyList<ReviewDto>> GetByMovieAsync(int movieId);
        Task<ReviewDto?> AddAsync(int movieId, ReviewCreateDto dto);

    }
}
