using movieAPI_v1.Models;
using movieAPI_v1.DTOs;

namespace movieAPI_v1.Mappers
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
