using Movie.Core.DomainContracts;
using Movie.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Movie.Data.Repositories
{
	internal class MovieRepository(MovieApiContext context) : IMovieRepository
	{
		public void Add(VideoMovie movie)
		{
			context.Movies.Add(movie);
		}

		public Task<bool> AnyAsync(int id)
		{
			return context.Movies.AnyAsync(m => m.Id == id);
		}

		public async Task<IEnumerable<VideoMovie>> GetAllAsync()
		{
			return await context.Movies.ToListAsync();
		}

		public async Task<VideoMovie?> GetAsync(int id, bool includeActors = false)
		{
			IQueryable<VideoMovie> query = context.Movies;

			if (includeActors)
			{
				query = query.Include(m => m.MovieActors);
			}

			return await query.FirstOrDefaultAsync(m => m.Id == id);
		}

		public void Remove(VideoMovie movie)
		{
			context.Movies.Remove(movie);
		}

		public void Update(VideoMovie movie)
		{
			context.Movies.Update(movie);
		}
	}
}
