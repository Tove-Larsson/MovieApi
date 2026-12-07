

namespace Movie.Core.DomainContracts
{
	public interface IGenreRepository
	{
		Task<bool> AnyAsync(int id);
	}
}
