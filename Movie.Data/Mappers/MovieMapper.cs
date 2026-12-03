using Movie.Core.Models;
using Movie.Core.DTOs;

namespace Movie.Data.Mappers
{
    public static class MovieMapper
    {
        public static MovieDto ToDto(this Movies movie) => new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        };
    }
}
