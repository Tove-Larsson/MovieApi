using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

[Route("api/[controller]")]
[ApiController]
public class MoviesController(IServiceManager serviceManager) : ControllerBase
{
    private readonly IServiceManager _serviceManager = serviceManager;

	// GET: api/Movies
	[HttpGet]
    public async Task<ActionResult<PagedResult<MovieDto>>> GetMovie([FromQuery] PagingParameters paging, string? genre, int? year)
    {
        var pagedMovies = await _serviceManager.MovieService.GetMoviesAsync(paging, genre, year);

		return Ok(pagedMovies);
	}

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movieDto = await _serviceManager.MovieService.GetMovieByIdAsync(id);

		if (movieDto == null)
		{
			return NotFound();
		}

        return movieDto;
    }

	// GET: api/Movies/5/details
	[HttpGet("{id}/details")]
	public async Task<ActionResult<MovieDetailDto>> GetDetails(int id)
    {
        var movieDetailDto = await _serviceManager.MovieService.GetMovieDetailsAsync(id);

		if (movieDetailDto == null)
		{
			return NotFound();
		}

        return movieDetailDto;
    }

    // PUT: api/Movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateMovieDto)
    {
        var isUpdated = await _serviceManager.MovieService.UpdateMovieAsync(id, updateMovieDto);

        if (!isUpdated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movieCreateDto)
    {
        var movieDto = await _serviceManager.MovieService.CreateMovieAsync(movieCreateDto);

        if (movieDto == null)
        {
            return Problem(
                title: "Genre not found",
                detail: $"No genre with id {movieCreateDto.GenreId} exists.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        return CreatedAtAction(nameof(GetMovie), new { id = movieDto.Id }, movieDto);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var isDeleted = await _serviceManager.MovieService.DeleteMovieAsync(id);

        if (!isDeleted)
        {
            return NotFound();
        }
        
        return NoContent();
    }

    [HttpPatch("{id}")]
    public async Task<IActionResult> PatchMovie(int id, [FromBody] JsonPatchDocument<MoviePatchDto> patchDocument)
    {
        if (patchDocument == null)
        {
            return BadRequest();
        }

        var isPatched = await _serviceManager.MovieService.PatchMovieAsync(id, patchDocument);

        if (isPatched == false)
        {
            return NotFound();
        }

        return NoContent();
	}
}
