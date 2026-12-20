using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Exceptions;
using Movie.Core.Mappers;
using Movie.Core.Models;
using Movie.Services.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
    public class MovieService(IUnitOfWork unitOfWork) : IMovieService
    {
        public async Task<IReadOnlyList<MovieDto>> GetAllAsync()
        {
            var movies = await unitOfWork.Movies.GetAllAsync();
            return movies.Select(m => m.ToDto()).ToList();
        }
        public async Task<MovieDto?> GetAsync(int id)
        {
            var movie = await unitOfWork.Movies.GetAsync(id);
            return movie?.ToDto(); //null-conditional operatorn. returnerar null om " var movie" är null, och skapar inte en dto, om den inte är null anropas ToDto()
        }
        public async Task<MovieDto> CreateAsync(MovieCreateDto dto)
        {
            if (await unitOfWork.Movies.TitleExistsAsync(dto.Title))
            {
                throw new TitleAlreadyExistsException(dto.Title);
            }
            var genre = await unitOfWork.Genres.GetAsync(dto.GenreId)
                ?? throw new GenreNotFoundException(dto.GenreId);        
            var movie = new Movies
            {
                Title = dto.Title,
                Year = dto.Year,
                GenreId = genre.Id,
                Genre = genre,
                Duration = dto.Duration
            };

            unitOfWork.Movies.Add(movie);
            await unitOfWork.CompleteAsync();

            return movie.ToDto();
        }
        /// Angående return type bool: tjänsten ska inte veta om något om HTTP, det är controlern som översätter false till 404.
        public async Task<bool> UpdateAsync(int id, MovieUpdateDto dto)
        {
            
            var movie = await unitOfWork.Movies.GetAsync(id);
            if (movie == null)
                return false;
            if (await unitOfWork.Movies.TitleExistsAsync(dto.Title, id))
            {
                throw new TitleAlreadyExistsException(dto.Title);
            }
            var genre = await unitOfWork.Genres.GetAsync(dto.GenreId)
                ?? throw new GenreNotFoundException(dto.GenreId);
            //Budgetregeln här
            if (genre.Name == "Dokumentär" && movie.Details?.Budget > 1000000)
                throw new BudgetLimitExceededException(movie.Id);

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.GenreId = genre.Id;
            movie.Genre = genre;
            movie.Duration = dto.Duration;

            unitOfWork.Movies.Update(movie);
            await unitOfWork.CompleteAsync();

            return true;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await unitOfWork.Movies.GetAsync(id);
            if (movie == null)
                return false;

            unitOfWork.Movies.Remove(movie);
            await unitOfWork.CompleteAsync();

            return true;
        }

        public async Task<PagedResult<MovieDto>> GetPagedAsync(MovieQueryParameters parameters)
        {
            var movies = await unitOfWork.Movies.GetPagedAsync(parameters.Page, parameters.PageSize);
            var totalItems = await unitOfWork.Movies.CountAsync();

            return new PagedResult<MovieDto>
            {
                Items = movies.Select(m => m.ToDto()).ToList(),
                TotalItems = totalItems,
                CurrentPage = parameters.Page,
                PageSize = parameters.PageSize
            };
        }

        public async Task<MoviePatchDto?> GetWithRelationsForPatchAsync(int id)
        {
            var movie = await unitOfWork.Movies.GetWithRelationsAsync(id);

            if (movie == null)
                return null;

            return new MoviePatchDto
            {
                Title = movie.Title,
                Year = movie.Year,
                GenreId = movie.GenreId,
                Duration = movie.Duration,
                Details = 
                {
                    Budget = movie.Details?.Budget ?? 0,
                    Synopsis = movie.Details?.Synopsis ?? "",
                    Language = movie.Details?.Language ?? ""
                }

            };
        }

        public async Task<bool> PatchAsync(int id, MoviePatchDto dto)
        {
            if (await unitOfWork.Movies.TitleExistsAsync(dto.Title, id))
            {
                throw new TitleAlreadyExistsException(dto.Title);
            }
            var genre = await unitOfWork.Genres.GetAsync(dto.GenreId)
                ?? throw new GenreNotFoundException(dto.GenreId);
            
            if (genre.Name == "Dokumentär" && dto.Details.Budget > 1000000)
                throw new BudgetLimitExceededException(id);

            var movie = await unitOfWork.Movies.GetAsync(id);
            if (movie != null)
            {
                movie.Title = dto.Title;
                movie.Year = dto.Year;
                movie.GenreId = dto.GenreId;
                movie.Duration = dto.Duration;

                movie.Details ??= new(); //skapar ny om null
                movie.Details.Synopsis = dto.Details.Synopsis;
                movie.Details.Budget = dto.Details.Budget;
                movie.Details.Language = dto.Details.Language;

                unitOfWork.Movies.Update(movie);
                await unitOfWork.CompleteAsync();
                return true;
            }
            return false;
        }

     }
}
