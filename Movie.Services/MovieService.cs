using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Exceptions;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Services
{
	public class MovieService(IUnitOfWork unitOfWork) : IMovieService
	{
		public async Task<MovieDto?> CreateMovieAsync(MovieCreateDto movieCreateDto)
		{
			var genreExists = await unitOfWork.Genres.AnyAsync(movieCreateDto.GenreId);

			if (!genreExists)
			{
				return null;
			}

			var titleExist = await unitOfWork.Movies.TitleExistsAsync(movieCreateDto.Title);

			if (titleExist)
			{
				throw new ConflictException($"A movie with title: {movieCreateDto.Title} already exists");
			}

			var entity = new VideoMovie
			{
				Title = movieCreateDto.Title,
				Year = movieCreateDto.Year,
				GenreId = movieCreateDto.GenreId,
				Duration = movieCreateDto.Duration
			};

			unitOfWork.Movies.Add(entity);
			await unitOfWork.CompleteAsync();

			// Fetch the movie again so the genre comes with it, (GetAsync has Include for genre)
			var movie = await unitOfWork.Movies.GetAsync(entity.Id);

			if (movie == null)
			{
				return null;
			}

			var movieDto = new MovieDto
			{
				Id = movie.Id,
				Title = movie.Title,
				Year = movie.Year,
				Genre = movie.Genre.Name,
				Duration = movie.Duration
			};

			return movieDto;
		}

		public async Task<bool> DeleteMovieAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id);
			if (movie == null)
			{
				return false;
			}

			unitOfWork.Movies.Remove(movie);
			await unitOfWork.CompleteAsync();

			return true;
		}

		public async Task<MovieDto?> GetMovieByIdAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id);

			if (movie == null)
			{
				return null;
			}

			var movieDto = new MovieDto
			{
				Id = movie.Id,
				Title = movie.Title,
				Year = movie.Year,
				Genre = movie.Genre.Name,
				Duration = movie.Duration
			};

			return movieDto;
		}

		public async Task<MovieDetailDto?> GetMovieDetailsAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);

			if (movie == null)
			{
				return null;
			}

			var movieDetailDto = new MovieDetailDto
			{
				Synopsis = movie.MovieDetails?.Synopsis,
				Language = movie.MovieDetails?.Language,
				Budget = movie.MovieDetails?.Budget,
				Movie = new MovieDto
				{
					Id = movie.Id,
					Title = movie.Title,
					Year = movie.Year,
					Genre = movie.Genre.Name,
					Duration = movie.Duration
				},
				Actors = movie.MovieActors.Select(ma => new ActorDto
				{
					Id = ma.Actor.Id,
					Name = ma.Actor.Name,
					BirthYear = ma.Actor.BirthYear,
				}).ToList(),
				Reviews = movie.Reviews.Select(r => new ReviewDto
				{
					Id = r.Id,
					ReviewerName = r.ReviewerName,
					Comment = r.Comment,
					Rating = r.Rating
				}).ToList()
			};

			return movieDetailDto;
		}

		public async Task<PagedResult<MovieDto>> GetMoviesAsync(PagingParameters paging, string? genre, int? year)
		{
			var movies = await unitOfWork.Movies.GetAllAsync(paging, genre, year);

			var movieDtos = movies.Data
				.Select(m => new MovieDto
				{
					Id = m.Id,
					Title = m.Title,
					Year = m.Year,
					Genre = m.Genre.Name,
					Duration = m.Duration,
				})
				.ToList();

			return new PagedResult<MovieDto>
			{
				Data = movieDtos,
				Meta = movies.Meta
			};
		}

		public async Task<bool> UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto)
		{
			var entity = await unitOfWork.Movies.GetAsync(id);

			if (entity == null)
			{
				return false;
			}

			var titleExist = await unitOfWork.Movies.TitleExistsAsync(updateMovieDto.Title, id);

			if (titleExist)
			{
				throw new ConflictException($"A movie with title: {updateMovieDto.Title} already exists");
			}

			entity.Title = updateMovieDto.Title;
			entity.Year = updateMovieDto.Year;
			entity.GenreId = updateMovieDto.GenreId;
			entity.Duration = updateMovieDto.Duration;
			
			await unitOfWork.CompleteAsync();
			

			return true;
		}
	}
}