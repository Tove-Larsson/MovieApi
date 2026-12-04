using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Service.Contracts;

namespace Movie.Services
{
	internal class ReviewService(IUnitOfWork unitOfWork) : IReviewService
	{
		public Task<ReviewDto?> CreateReviewForMovieAsync(int movieId, ReviewCreateDto reviewCreateDto)
		{
			throw new NotImplementedException();
		}

		public Task<bool> DeleteReviewAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<ReviewDto?> GetReviewByIdAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ReviewDto>> GetReviewsAsync()
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ReviewDto>?> GetReviewsForMovieAsync(int movieId)
		{
			throw new NotImplementedException();
		}

		public Task<bool> UpdateReviewAsync(int id, ReviewUpdateDto reviewUpdateDto)
		{
			throw new NotImplementedException();
		}
	}
}
