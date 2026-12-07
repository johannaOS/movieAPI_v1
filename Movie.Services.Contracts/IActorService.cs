using System;
using System.Collections.Generic;
using System.Text;
using Movie.Core.DTOs;

namespace Movie.Services.Contracts
{
    public interface IActorService
    {
        Task<IEnumerable<ActorDto>> GetAllAsync();
        Task<ActorDto?> GetAsync(int id);
    }
}
