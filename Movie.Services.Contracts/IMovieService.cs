using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IMovieService
    {
        Task <IReadOnlyList<MovieDto>> GetAllAsync ();
        Task <MovieDto> GetAsync(int id);
        Task <MovieDto> CreateAsync(MovieCreateDto dto);
        Task UpdateAsync(int id, MovieUpdateDto dto); 
        Task DeleteAsync(int id);
        Task<PagedResult<MovieDto>> GetPagedAsync(MovieQueryParameters parameters);
        Task<MoviePatchDto> GetWithRelationsForPatchAsync(int id);
        Task PatchAsync(int id, MoviePatchDto dto);

    }
}
