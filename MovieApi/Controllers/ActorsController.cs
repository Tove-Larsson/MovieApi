using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Models;
using Movie.Core.Dtos;
using Movie.Core.DomainContracts;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ActorsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/Actors
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActorDto>>> GetActor()
    {
        var actors = await _unitOfWork.Actors.GetAllAsync();

        var actorDtos = actors
            .Select(a => new ActorDto
            {
                Id = a.Id,
                Name = a.Name,
                BirthYear = a.BirthYear
            })
            .ToList();

        return actorDtos;
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var entity = await _unitOfWork.Actors.GetAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        var reviewDto = new ActorDto
        {
            Id = entity.Id,
            Name = entity.Name,
            BirthYear = entity.BirthYear
        };

        return reviewDto;
    }

    // PUT: api/Actors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorUpdateDto)
    {
        var entity = await _unitOfWork.Actors.GetAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        entity.Name = actorUpdateDto.Name;
        entity.BirthYear = actorUpdateDto.BirthYear;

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

    // POST: api/Actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createActorDto)
    {
        var entity = new Actor
        {
            Name = createActorDto.Name,
            BirthYear = createActorDto.BirthYear,
        };
        
        _unitOfWork.Actors.Add(entity);
        await _unitOfWork.CompleteAsync();

        var actorDto = new ActorDto
        {
            Id = entity.Id,
            Name = entity.Name,
            BirthYear = entity.BirthYear
        };

        return CreatedAtAction(nameof(GetActor), new { id = actorDto.Id }, actorDto);
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        var actor = await _unitOfWork.Actors.GetAsync(id);

        if (actor == null)
        {
            return NotFound();
        }

        _unitOfWork.Actors.Remove(actor);
        await _unitOfWork.CompleteAsync();

        return NoContent();
    }

    // POST: api/movies/3/actors/2
	[HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult> PostActorToMovie(int movieId, int actorId)
    {
        var movie = await _unitOfWork.Movies.GetAsync(movieId, true);

		if (movie == null)
		{
			return NotFound();
		}

        var actor = await _unitOfWork.Actors.GetAsync(actorId);

        if (actor == null)
        {
            return NotFound();
        }

        if (movie.MovieActors.Any(a => a.ActorId == actorId))
        {
            return Conflict();
        }

		var movieActor = new MovieActor
		{
			MovieId = movieId,
			ActorId = actorId
		};

		movie.MovieActors.Add(movieActor);
        await _unitOfWork.CompleteAsync();

		return NoContent();
	}

    // POST /api/movies/{movieId}/actors
    [HttpPost("~/api/movies/{movieId}/actors")]
    public async Task<ActionResult> PostMovieActor(int movieId, MovieActorCreateDto movieActorCreateDto)
    {
		var movie = await _unitOfWork.Movies.GetAsync(movieId, true);

		if (movie == null)
		{
			return NotFound();
		}

		var actor = await _unitOfWork.Actors.GetAsync(movieActorCreateDto.ActorId);

		if (actor == null)
		{
			return NotFound();
		}

		if (movie.MovieActors.Any(a => a.ActorId == movieActorCreateDto.ActorId))
		{
			return Conflict();
		}

		var movieActor = new MovieActor
		{
			MovieId = movieId,
			ActorId = movieActorCreateDto.ActorId,
            Role = movieActorCreateDto.Role,
            
		};

		movie.MovieActors.Add(movieActor);
        await _unitOfWork.CompleteAsync();

		return NoContent();
	}
    
}
