using Microsoft.AspNetCore.Mvc;
using Movie.Core.DTOs;
using Movie.Core.Exceptions;
using Movie.Services.Contracts;
using System.Text.Json;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Movie.Data;

namespace Movie.Presentation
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

       
        // PUT: api/Movies/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, MovieUpdateDto dto)
        {
            try
            {
                var updated = await serviceManager.MovieService.UpdateAsync(id, dto);

                if (!updated)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (GenreNotFoundException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ogiltig genre");
            }
            catch (BudgetLimitExceededException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ogiltig budget");
            }
            catch (TitleAlreadyExistsException ex)
            {
                return Problem(
                   detail: ex.Message,
                   statusCode: StatusCodes.Status400BadRequest,
                   title: "Titeln finns redan");
            }
        }

        // POST: api/Movie
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto dto)
        {
            try 
            {
                var created = await serviceManager.MovieService.CreateAsync(dto);

                return CreatedAtAction(nameof(GetMovie), new { id = created.Id }, created);
            }
            catch (GenreNotFoundException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ogiltig genre");
            }
            catch (TitleAlreadyExistsException ex)
            {
                return Problem(
                   detail: ex.Message,
                   statusCode: StatusCodes.Status400BadRequest,
                   title: "Titeln finns redan");
            }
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

        // POST api/movies/{movieId}/actors
        [HttpPost("{movieId}/actors")]
        public async Task<ActionResult<ActorDto>> AddActor(ActorCreateDto dto, int movieId)
        {
            try
            {
                var newActorDto = await serviceManager.ActorService.CreateAsync(dto, movieId);
                if (newActorDto == null)
                    return NotFound();

                return Ok(newActorDto); 
            }
            catch (ActorLimitExceededException ex) 
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest, 
                    title: "Ogiltigt antal skådespelare");
            }

        }

        // POST api/movies/{movieId}/reviews
        [HttpPost("{movieId}/reviews")]
        public async Task<ActionResult<ReviewDto>> AddReview(ReviewCreateDto dto, int movieId)
        {
            try
            {
                var newReviewDto = await serviceManager.ReviewService.AddAsync(movieId, dto);
                if (newReviewDto == null)
                    return NotFound();

                return Ok(newReviewDto);
            }
            catch (ReviewLimitExceededException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Gräns för reviews nådd");
            }

        }

        // PATCH api/movies/{movieId}
        [HttpPatch("{movieId}")]
        public async Task<IActionResult> PatchMovie(int movieId, JsonPatchDocument<MoviePatchDto> patchDocument)
        {
            var movieForPatch = await serviceManager.MovieService.GetWithRelationsForPatchAsync(movieId);
            if (movieForPatch == null)
                return NotFound();
            
            // 1. Applicera patchen. Fel i själva patchen, som en sökväg som inte finns,
            //    läggs i ModelState i stället för att kasta ett undantag.
            patchDocument.ApplyTo(movieForPatch, error =>
            {
                ModelState.AddModelError(error.AffectedObject.GetType().Name, error.ErrorMessage);
            });

            // 2. Kör valideringsattributen ([Required], [Range] osv.) på den patchade DTO:n.
            //    Felen hamnar också i ModelState.
            TryValidateModel(movieForPatch);

            // 3. Om något fel finns, svara 400 innan servicen anropas.
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var patched = await serviceManager.MovieService.PatchAsync(movieId, movieForPatch);
                if (!patched)
                {
                    return NotFound();
                }

                return NoContent();
            }
            catch (GenreNotFoundException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ogiltig genre");
            }
            catch (BudgetLimitExceededException ex)
            {
                return Problem(
                    detail: ex.Message,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "Ogiltig budget");
            }
            catch (TitleAlreadyExistsException ex)
            {
                return Problem(
                   detail: ex.Message,
                   statusCode: StatusCodes.Status400BadRequest,
                   title: "Titeln finns redan");
            }

        }

    }
}
