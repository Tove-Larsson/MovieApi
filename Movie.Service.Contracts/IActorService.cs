using Movie.Core.Dtos;


namespace Movie.Service.Contracts
{
	public interface IActorService
	{
		Task<IEnumerable<ActorDto>> GetActorsAsync();
		Task<ActorDto?> GetActorByIdAsync(int id);
		Task<bool> UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto);
		Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto);
		Task<bool> DeleteActorAsync(int id);
		Task<bool> AddActorToMovieAsync(int movieId, int actorId);
		Task<bool> AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto);
	}
}
