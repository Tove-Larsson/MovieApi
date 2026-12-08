using Microsoft.AspNetCore.JsonPatch.SystemTextJson;
using Microsoft.AspNetCore.JsonPatch.SystemTextJson.Exceptions;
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
		private const string DocumentaryGenreName = "Documentary";
		private const int MaxDocumentaryBudget = 1_000_000;

		public async Task<MovieDto> CreateMovieAsync(MovieCreateDto movieCreateDto)
		{
			var genreExists = await unitOfWork.Genres.AnyAsync(movieCreateDto.GenreId);

			if (!genreExists)
			{
				throw new BadRequestException($"The genre with id {movieCreateDto.GenreId} does not exist, please enter a valid Genre id");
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
				throw new NotFoundException("No Movie was found");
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

		public async Task DeleteMovieAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id);
			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with {id}");
			}

			unitOfWork.Movies.Remove(movie);
			await unitOfWork.CompleteAsync();

		}

		public async Task<MovieDto> GetMovieByIdAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetAsync(id);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {id}");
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

		public async Task<MovieDetailDto> GetMovieDetailsAsync(int id)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {id}");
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

		public async Task UpdateMovieAsync(int id, MovieUpdateDto updateMovieDto)
		{
			var entity = await unitOfWork.Movies.GetAsync(id);

			if (entity == null)
			{
				throw new NotFoundException($"No movie was found with id {id}");
			}

			var genreExists = await unitOfWork.Genres.AnyAsync(updateMovieDto.GenreId);

			if (!genreExists)
			{
				throw new BadRequestException($"The genre with id {updateMovieDto.GenreId} does not exist, please enter a valid Genre id");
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
		}

		public async Task PatchMovieAsync(int id, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id);

			if (movie == null)
			{
				throw new NotFoundException($"No movie was found with id {id}");
			}

			var dto = new MoviePatchDto
			{
				Title = movie.Title,
				Year = movie.Year,
				Duration = movie.Duration,
				Synopsis = movie.MovieDetails?.Synopsis,
				Language = movie.MovieDetails?.Language,
				Budget = movie.MovieDetails?.Budget
			};

			try
			{
				patchDocument.ApplyTo(dto);
			}
			catch (JsonPatchException ex)
			{
				throw new BadRequestException($"The patch document is invalid: {ex.Message}");
			}

			if (dto.Budget < 0)
			{
				throw new BadRequestException("Budget cannot be negative.");
			}

			var isDocumentary = string.Equals(
				movie.Genre.Name, DocumentaryGenreName, StringComparison.OrdinalIgnoreCase);

			if (isDocumentary && dto.Budget > MaxDocumentaryBudget)
			{
				throw new BadRequestException(
					$"A documentary cannot have a budget over {MaxDocumentaryBudget}.");
			}

			if (await unitOfWork.Movies.TitleExistsAsync(dto.Title, id))
			{
				throw new ConflictException($"A movie with title: {dto.Title} already exists");
			}

			movie.Title = dto.Title;
			movie.Year = dto.Year;
			movie.Duration = dto.Duration;

			if (dto.Synopsis != null || dto.Language != null || dto.Budget != null)
			{
				movie.MovieDetails ??= new MovieDetails();
				movie.MovieDetails.Synopsis = dto.Synopsis ?? string.Empty;
				movie.MovieDetails.Language = dto.Language ?? string.Empty;
				movie.MovieDetails.Budget = dto.Budget;
			}

			await unitOfWork.CompleteAsync();
		}
	}
}