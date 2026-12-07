using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class ActorServices(IUnitOfWork unitOfWork) : IActorService
    {
        public async Task<IReadOnlyList<ActorDto>> GetAllAsync()
        {
            var actors = await unitOfWork.Actors.GetAllAsync();

            return actors.Select( a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            }).ToList();
        }
        public async Task<ActorDto?> GetAsync(int id)
        {
            var actor = await unitOfWork.Actors.GetAsync(id);
            if (actor == null)
                return null;

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }
    }
}
