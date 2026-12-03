

using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories
{
	public class UnitOfWork(MovieApiContext context) : IUnitOfWork
	{
		public IMovieRepository Movies => new MovieRepository(context);

		public Task CompleteAsync()
		{
			return context.SaveChangesAsync();
		}
	}
}
