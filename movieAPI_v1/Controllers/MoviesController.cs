using Microsoft.AspNetCore.Mvc;
using Movie.Core.DomainContracts;
using Movie.Core.DTOs;
using Movie.Core.Mappers;
using Movie.Core.Models;
using Movie.Services;
using Movie.Services.Contracts;
using System.Text.Json;

namespace MovieAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController(IServiceManager serviceManager) : ControllerBase
    {
        // GET: api/Movies?page=1&pageSize=10
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<MovieDto>>> GetMovies([FromQuery] MovieQueryParameters parameters)
        {
            var result = await serviceManager.MovieService.GetPagedAsync(parameters);

            var metadata = new
            {
                result.TotalItems,
                result.CurrentPage,
                result.TotalPages,
                result.PageSize
            };

            Response.Headers["X-Pagination"] = JsonSerializer.Serialize(metadata);

            return Ok(result.Items);
        }


        // GET: api/Movie/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieDto>> GetMovie(int id)
        {
            var movie = await serviceManager.MovieService.GetAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return movie;
        }

        // PUT: api/Movie/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            var updated = await serviceManager.MovieService.UpdateAsync(id, dto);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }

        // POST: api/Movie
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            var created = await serviceManager.MovieService.CreateAsync(dto);

            return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
        }

        // DELETE: api/Movie/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var deleted = await serviceManager.MovieService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }

    }
}
