using Movie.Core.Dtos;

namespace Movie.Service.Contracts
{
	public interface IReviewService
	{
		Task<IEnumerable<ReviewDto>> GetReviewsAsync();
		Task<ReviewDto?> GetReviewByIdAsync(int id);
		Task<bool> UpdateReviewAsync(int id, ReviewUpdateDto reviewUpdateDto);
		Task<bool> DeleteReviewAsync(int id);
		Task<IEnumerable<ReviewDto>?> GetReviewsForMovieAsync(int movieId);
		Task<ReviewDto?> CreateReviewForMovieAsync(int movieId, ReviewCreateDto reviewCreateDto);

	}
}
