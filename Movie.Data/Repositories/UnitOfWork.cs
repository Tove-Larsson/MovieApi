

using Movie.Core.DomainContracts;

namespace Movie.Data.Repositories
{
	public class UnitOfWork(MovieApiContext context) : IUnitOfWork
	{
		public IMovieRepository Movies => throw new NotImplementedException();

		public Task CompleteAsync()
		{
			throw new NotImplementedException();
		}
	}
}
