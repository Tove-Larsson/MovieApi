using Moq;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;

namespace Movie.Services.Tests
{
	public class MovieServiceTests
	{
		[Fact]
		public async Task CreateMovieAsync_TitleAlreadyExists_ThrowsConflictException()
		{
			// Arrange
			var genres = new Mock<IGenreRepository>();
			var movies = new Mock<IMovieRepository>();
			var unitOfWork = new Mock<IUnitOfWork>();

			unitOfWork.Setup(u => u.Genres).Returns(genres.Object);
			unitOfWork.Setup(u => u.Movies).Returns(movies.Object);

			genres.Setup(g => g.AnyAsync(1)).ReturnsAsync(true);
			movies.Setup(m => m.TitleExistsAsync("The Matrix", It.IsAny<int?>())).ReturnsAsync(true);

			var service = new MovieService(unitOfWork.Object);
			var dto = new MovieCreateDto { Title = "The Matrix", Year = 1999, GenreId = 1, Duration = 136 };

			// Act + Assert
			await Assert.ThrowsAsync<ConflictException> (() => service.CreateMovieAsync(dto));

			// Nothing should be saved
			unitOfWork.Verify(u => u.CompleteAsync(), Times.Never);
		}
	}
}
