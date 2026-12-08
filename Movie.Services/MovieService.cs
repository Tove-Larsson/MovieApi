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
		private const int MaxDocumentaryActors = 10;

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
			var movie = await unitOfWork.Movies.GetWithDetailsAsync(id)
				?? throw new NotFoundException($"No movie was found with id {id}");

			var dto = ApplyPatchToDto(movie, patchDocument);

			await ValidatePatchedMovieAsync(movie, dto, id);

			ApplyPatchedValuesToMovie(movie, dto, patchDocument);

			await unitOfWork.CompleteAsync();
		}

		private static MoviePatchDto ApplyPatchToDto(
			VideoMovie movie, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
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

			return dto;
		}

		private async Task ValidatePatchedMovieAsync(VideoMovie movie, MoviePatchDto dto, int id)
		{
			if (dto.Budget < 0)
			{
				throw new BadRequestException("Budget cannot be negative.");
			}

			var actorCount = movie.MovieActors?.Count ?? 0;
			ValidateDocumentaryRules(movie.Genre?.Name, actorCount, dto.Budget);

			if (await unitOfWork.Movies.TitleExistsAsync(dto.Title, id))
			{
				throw new ConflictException($"A movie with title: {dto.Title} already exists");
			}
		}

		private static void ApplyPatchedValuesToMovie(
			VideoMovie movie, MoviePatchDto dto, JsonPatchDocument<MoviePatchDto> patchDocument)
		{
			movie.Title = dto.Title;
			movie.Year = dto.Year;
			movie.Duration = dto.Duration;

			bool touchesSynopsis = HasOperationOnPath(patchDocument, "synopsis");
			bool touchesLanguage = HasOperationOnPath(patchDocument, "language");
			bool touchesBudget = HasOperationOnPath(patchDocument, "budget");

			if (!touchesSynopsis && !touchesLanguage && !touchesBudget)
			{
				return;
			}

			movie.MovieDetails ??= new MovieDetails();

			if (touchesSynopsis)
			{
				movie.MovieDetails.Synopsis = dto.Synopsis ?? string.Empty;
			}

			if (touchesLanguage)
			{
				movie.MovieDetails.Language = dto.Language ?? string.Empty;
			}

			if (touchesBudget)
			{
				movie.MovieDetails.Budget = dto.Budget;
			}
		}

		private static void ValidateDocumentaryRules(string? genreName, int actorCount, decimal? budget)
		{
			if (!string.Equals(genreName, DocumentaryGenreName, StringComparison.OrdinalIgnoreCase))
			{
				return;
			}

			if (actorCount > MaxDocumentaryActors && budget.HasValue && budget.Value > MaxDocumentaryBudget)
			{
				throw new BadRequestException(
					$"A documentary cannot have more than {MaxDocumentaryActors} actors and a budget over {MaxDocumentaryBudget}.");
			}
		}

		private static bool HasOperationOnPath(
			JsonPatchDocument<MoviePatchDto> patchDocument, string propertyName) =>
			patchDocument.Operations.Any(op => op.path.TrimStart('/').Equals(propertyName, StringComparison.OrdinalIgnoreCase));
	}
}