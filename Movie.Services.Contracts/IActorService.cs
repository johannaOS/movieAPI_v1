using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IActorService
    {
        Task<IReadOnlyList<ActorDto>> GetAllAsync();
        Task<ActorDto?> GetAsync(int id);
        //input: ActorCreateDto, movie id
        Task<ActorDto?> CreateAsync(ActorCreateDto dto, int movieId);
    }
}
