using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Services.Contracts;
using Movie.Core.Exceptions;
using Movie.Core.Models;

namespace Movie.Services
{
    public class ActorService(IUnitOfWork unitOfWork) : IActorService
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
        public async Task<ActorDto?> CreateAsync(ActorCreateDto dto, int movieId)
        {
            var movie = await unitOfWork.Movies.GetWithRelationsAsync(movieId);
            if (movie == null)
                return null; //controllern gör om till 404 fel
            if (movie.Genre.Name == "Dokumentär" && movie.Actors.Count > 9)
                throw new ActorLimitExceededException(movieId);

            var actor = new Actor
            {
                Name = dto.Name,
                BirthYear = dto.BirthYear
            };
            //updatera movies med actor
            movie.Actors.Add( actor );

            await unitOfWork.CompleteAsync();

            return new ActorDto
            {
                Id = actor.Id,
                Name = actor.Name,
                BirthYear = actor.BirthYear
            };
        }

    }
}
