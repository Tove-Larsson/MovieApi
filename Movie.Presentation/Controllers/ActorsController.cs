using Microsoft.AspNetCore.Mvc;
using Movie.Core.Dtos;
using Movie.Core.Paging;
using Movie.Service.Contracts;

[Route("api/[controller]")]
[ApiController]
public class ActorsController : ControllerBase
{
    private readonly IServiceManager _serviceManager;
    public ActorsController(IServiceManager serviceManager)
    {
		_serviceManager = serviceManager;
    }

    // GET: api/Actors
    [HttpGet]
    public async Task<ActionResult<PagedResult<ActorDto>>> GetActor([FromQuery] PagingParameters paging)
    {
        var actorDtos = await _serviceManager.ActorService.GetActorsAsync(paging);

        return Ok(actorDtos);
    }

    // GET: api/Actors/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ActorDto>> GetActor(int id)
    {
        var actorDto = await _serviceManager.ActorService.GetActorByIdAsync(id);

        if (actorDto == null)
        {
            return NotFound();
        }

        return actorDto;
    }

    // PUT: api/Actors/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutActor(int id, ActorUpdateDto actorUpdateDto)
    {
        var isUpdated =  await _serviceManager.ActorService.UpdateActorAsync(id, actorUpdateDto);

        if (!isUpdated)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/Actors
    [HttpPost]
    public async Task<ActionResult<ActorDto>> PostActor(ActorCreateDto createActorDto)
    {
        var actorDto = await _serviceManager.ActorService.CreateActorAsync(createActorDto);

        return CreatedAtAction(nameof(GetActor), new { id = actorDto.Id }, actorDto);
    }

    // DELETE: api/Actors/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteActor(int id)
    {
        var isDeleted = await _serviceManager.ActorService.DeleteActorAsync(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    // POST: api/movies/3/actors/2
	[HttpPost("~/api/movies/{movieId}/actors/{actorId}")]
    public async Task<ActionResult> PostActorToMovie(int movieId, int actorId)
    {
        var isActorPostedToMovie = await _serviceManager.ActorService.AddActorToMovieAsync(movieId, actorId);

		if (!isActorPostedToMovie)
		{
			return NotFound();
		}

		return NoContent();
	}

    // POST /api/movies/{movieId}/actors
    [HttpPost("~/api/movies/{movieId}/actors")]
    public async Task<ActionResult> PostMovieActor(int movieId, MovieActorCreateDto movieActorCreateDto)
    {
        var isPosted = await _serviceManager.ActorService.AddMovieActorAsync(movieId, movieActorCreateDto);

		if (!isPosted)
		{
			return NotFound();
		}

		return NoContent();
	}
    
}
