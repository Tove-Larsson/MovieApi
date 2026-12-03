using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
	internal class ReviewRepository(MovieApiContext context) : IReviewRepository
	{
		public void Add(Review review)
		{
			context.Reviews.Add(review);
		}

		public Task<bool> AnyAsync(int id)
		{
			return context.Reviews.AnyAsync(r => r.Id == id);
		}

		public async Task<IEnumerable<Review>> GetAllAsync()
		{
			return await context.Reviews.ToListAsync();
		}

		public async Task<Review?> GetAsync(int id)
		{
			return await context.Reviews.SingleOrDefaultAsync(r => r.Id == id);
		}

		public void Remove(Review review)
		{
			context.Reviews.Remove(review);
		}

		public void Update(Review review)
		{
			context.Reviews.Update(review);
		}

		public async Task<IEnumerable<Review>> ByMovieAsync(int movieId)
		{
			return await context.Reviews
				.Where(r => r.MovieId == movieId)
				.ToListAsync();
		}
	}
}
