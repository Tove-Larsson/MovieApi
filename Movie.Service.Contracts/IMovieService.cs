using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Movie.Core.Dtos;
using Movie.Core.Paging;

namespace Movie.Service.Contracts
{
	public interface IMovieService
	{
		Task<PagedResult<MovieDto>> GetMoviesAsync(PagingParameters paging, string? genre, int? year);
		Task<MovieDto?> GetMovieByIdAsync(int id);
		Task<MovieDetailDto?> GetMovieDetailsAsync(int id);
		Task<bool> UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto);
		Task<MovieDto?> CreateMovieAsync(MovieCreateDto movieCreateDto);
		Task<bool> DeleteMovieAsync(int id);
		Task<bool> PatchMovieAsync(int id, JsonPatchDocument<MoviePatchDto> patchDocument);
	}
}
