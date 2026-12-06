using Movie.Core.Dtos;
using Movie.Core.Paging;


namespace Movie.Service.Contracts
{
	public interface IActorService
	{
		Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging);
		Task<ActorDto?> GetActorByIdAsync(int id);
		Task<bool> UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto);
		Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto);
		Task<bool> DeleteActorAsync(int id);
		Task<bool> AddActorToMovieAsync(int movieId, int actorId);
		Task<bool> AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto);
	}
}
