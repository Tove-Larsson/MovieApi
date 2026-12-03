using Movie.Core.Dtos;

namespace Movie.Service.Contracts
{
	public interface IMovieService
	{
		Task<IEnumerable<MovieDto>> GetMoviesAsync(string? genre, int? year);
		Task<MovieDto?> GetMovieByIdAsync(int id);
		Task<MovieDetailDto?> GetMovieDetailsAsync(int id);
		Task<bool> UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto);
		Task<MovieDto> CreateMovieAsync(MovieCreateDto movieCreateDto);
		Task<bool> DeleteMovieAsync(int id);
	}
}
