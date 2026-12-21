using Movie.Core.Models;
using Movie.Core.DTOs;

namespace Movie.Core.Mappers
{
    public static class MovieMapper
    {
        public static MovieDto ToDto(this Movies movie) => new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre.Name,
            Duration = movie.Duration
        };
    }
}
