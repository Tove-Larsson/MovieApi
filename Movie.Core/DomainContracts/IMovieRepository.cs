using Movie.Core.Models;

namespace Movie.Core.DomainContracts
{
	public interface IMovieRepository
	{
		Task<IEnumerable<VideoMovie>> GetAllAsync(string? genre = null, int? year = null);
		Task<VideoMovie?> GetAsync(int id, bool includeActors = false);
		Task<bool> AnyAsync(int id);
		void Add(VideoMovie movie);
		void Update(VideoMovie movie);
		void Remove(VideoMovie movie);
		Task<VideoMovie?> GetWithDetailsAsync(int id);
	}
}
