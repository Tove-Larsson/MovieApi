using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories
{
	internal class GenreRepository(MovieApiContext context) : IGenreRepository
	{
		public async Task<bool> AnyAsync(int id)
		{
			return await context.Genres.AnyAsync(g => g.Id == id);
		}
	}
}
