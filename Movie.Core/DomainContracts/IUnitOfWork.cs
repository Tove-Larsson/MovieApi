

namespace Movie.Core.DomainContracts
{
	public interface IUnitOfWork
	{
		IMovieRepository Movies { get; }
		Task CompleteAsync();
	}
}
