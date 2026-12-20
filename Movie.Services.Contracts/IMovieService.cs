using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IMovieService
    {
        Task <IReadOnlyList<MovieDto>> GetAllAsync ();
        Task <MovieDto?> GetAsync(int id);
        Task <MovieDto> CreateAsync(MovieCreateDto dto);
        /// Angående return type bool: tjänsten ska inte veta om något om HTTP, det är controlern som översätter false till 404.
        Task<bool> UpdateAsync(int id, MovieUpdateDto dto); 
        Task <bool> DeleteAsync(int id);
        Task<PagedResult<MovieDto>> GetPagedAsync(MovieQueryParameters parameters);
        Task<MoviePatchDto?> GetWithRelationsForPatchAsync(int id);
        Task<bool> PatchAsync(int id, MoviePatchDto dto);

    }
}
