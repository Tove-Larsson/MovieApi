using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
	internal class MovieRepository(MovieApiContext context) : IMovieRepository
	{
		public void Add(VideoMovie movie)
		{
			throw new NotImplementedException();
		}

		public Task<bool> AnyAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<VideoMovie>> GetAllAsync()
		{
			throw new NotImplementedException();
		}

		public Task<VideoMovie?> GetAsync(int id)
		{
			throw new NotImplementedException();
		}

		public void Remove(VideoMovie movie)
		{
			throw new NotImplementedException();
		}

		public void Update(VideoMovie movie)
		{
			throw new NotImplementedException();
		}
	}
}
