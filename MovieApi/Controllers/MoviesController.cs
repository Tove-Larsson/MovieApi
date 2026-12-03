using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Dtos;
using Movie.Core.Models;
using Movie.Core.DomainContracts;

[Route("api/[controller]")]
[ApiController]
public class MoviesController(IUnitOfWork unitOfWork) : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

	// GET: api/Movies
	[HttpGet]
    public async Task<ActionResult<IEnumerable<MovieDto>>> GetMovie(string? genre, int? year)
    {
        var movies = await _unitOfWork.Movies.GetAllAsync(genre, year);

        var movieDto = movies
            .Select(m => new MovieDto
            {
                Id = m.Id,
                Title = m.Title,
                Year = m.Year,
                Genre = m.Genre,
                Duration = m.Duration,
            })
            .ToList();

        return movieDto;
    }

    // GET: api/Movies/5
    [HttpGet("{id}")]
    public async Task<ActionResult<MovieDto>> GetMovie(int id)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id);

		if (movie == null)
		{
			return NotFound();
		}

        var movieDto = new MovieDto
        {
            Id = movie.Id,
            Title = movie.Title,
            Year = movie.Year,
            Genre = movie.Genre,
            Duration = movie.Duration
        };

        return movieDto;
    }

	// GET: api/Movies/5/details
	[HttpGet("{id}/details")]
	public async Task<ActionResult<MovieDetailDto>> GetDetails(int id)
    {
        var movie = await _unitOfWork.Movies.GetWithDetailsAsync(id);

		if (movie == null)
		{
			return NotFound();
		}

        var movieDetailDto = new MovieDetailDto
        {
			Synopsis = movie.MovieDetails?.Synopsis,
			Language = movie.MovieDetails?.Language,
			Budget = movie.MovieDetails?.Budget,
			Movie = new MovieDto
			{
				Id = movie.Id,
				Title = movie.Title,
				Year = movie.Year,
				Genre = movie.Genre,
				Duration = movie.Duration
			},
			Actors = movie.MovieActors.Select(ma => new ActorDto
			{
				Id = ma.Actor.Id,
				Name = ma.Actor.Name,
				BirthYear = ma.Actor.BirthYear,

			}).ToList(),
			Reviews = movie.Reviews.Select(r => new ReviewDto
			{
				Id = r.Id,
				ReviewerName = r.ReviewerName,
				Comment = r.Comment,
				Rating = r.Rating
			}).ToList()
		};

        return movieDetailDto;
    }

    // PUT: api/Movies/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutMovie(int id, MovieUpdateDto updateMovieDto)
    {
        var entity = await _unitOfWork.Movies.GetAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        entity.Title = updateMovieDto.Title;
        entity.Year = updateMovieDto.Year;
        entity.Genre = updateMovieDto.Genre;
        entity.Duration = updateMovieDto.Duration;

        try
        {
            await _unitOfWork.CompleteAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict();
        }

        return NoContent();
    }

    // POST: api/Movies
    [HttpPost]
    public async Task<ActionResult<MovieDto>> PostMovie(MovieCreateDto movieCreateDto)
    {
        // Creates a new movie entity and copy the values from the incoming DTO
        var entity = new VideoMovie
        {
            Title = movieCreateDto.Title,
            Year = movieCreateDto.Year,
            Genre = movieCreateDto.Genre,
            Duration = movieCreateDto.Duration
        };

        _unitOfWork.Movies.Add(entity);
        await _unitOfWork.CompleteAsync();


		// Creates a MovieDto to send back to the client.
		var movieDto = new MovieDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Year = entity.Year,
            Genre = entity.Genre,
            Duration = entity.Duration
        };

        return CreatedAtAction(nameof(GetMovie), new { id = movieDto.Id }, movieDto);
    }

    // DELETE: api/Movies/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMovie(int id)
    {
        var movie = await _unitOfWork.Movies.GetAsync(id);
        if (movie == null)
        {
            return NotFound();
        }

        _unitOfWork.Movies.Remove(movie);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }
}
