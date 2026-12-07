using Microsoft.AspNetCore.Mvc;
using Movie.Core.Models;
using Movie.Core.DTOs;
using Movie.Core.DomainContracts;
using Movie.Core.Mappers;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController(IUnitOfWork unitOfWork) : ControllerBase
    {
        // GET: api/Movie
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie()
        {
            var movies = await unitOfWork.Movies.GetAllAsync();

            return movies.Select(m => m.ToDto()).ToList();
        }

        // GET: api/Movie/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await unitOfWork.Movies.GetAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return movie.ToDto();
        }

        // PUT: api/Movie/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            var movie = await unitOfWork.Movies.GetAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            movie.Title = dto.Title;
            movie.Year = dto.Year;
            movie.Genre = dto.Genre;
            movie.Duration = dto.Duration;

            unitOfWork.Movies.Update(movie);

            await unitOfWork.CompleteAsync();

            return NoContent();
        }

        // POST: api/Movie
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            var movie = new Movies
            {
                Title = dto.Title,
                Year = dto.Year,
                Genre = dto.Genre,
                Duration = dto.Duration
            };

            unitOfWork.Movies.Add(movie);
            await unitOfWork.CompleteAsync();

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, movie.ToDto());
        }

        // DELETE: api/Movie/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await unitOfWork.Movies.GetAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            unitOfWork.Movies.Remove(movie);
            await unitOfWork.CompleteAsync();

            return NoContent();
        }

    }
}
