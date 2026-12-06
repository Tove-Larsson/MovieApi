using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Core.Models;
using Movie.Core.Paging;
using Movie.Service.Contracts;

namespace Movie.Services
{
	internal class ActorService(IUnitOfWork unitOfWork) : IActorService
	{
		public async Task<bool> AddActorToMovieAsync(int movieId, int actorId)
		{
			var movie = await unitOfWork.Movies.GetAsync(movieId, true);

			if (movie == null)
			{
				return false;
			}

			var actor = await unitOfWork.Actors.GetAsync(actorId);

			if (actor == null)
			{
				return false;
			}

			if (movie.MovieActors.Any(a => a.ActorId == actorId))
			{
				return false;
			}

			var movieActor = new MovieActor
			{
				MovieId = movieId,
				ActorId = actorId
			};

			movie.MovieActors.Add(movieActor);
			await unitOfWork.CompleteAsync();

			return true;
		}

		public async Task<bool> AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto)
		{
			var movie = await unitOfWork.Movies.GetAsync(movieId, true);

			if (movie == null)
			{
				return false;
			}

			var actor = await unitOfWork.Actors.GetAsync(movieActorCreateDto.ActorId);

			if (actor == null)
			{
				return false;
			}

			if (movie.MovieActors.Any(a => a.ActorId == movieActorCreateDto.ActorId))
			{
				return false;
			}

			var movieActor = new MovieActor
			{
				MovieId = movieId,
				ActorId = movieActorCreateDto.ActorId,
				Role = movieActorCreateDto.Role,

			};

			movie.MovieActors.Add(movieActor);
			await unitOfWork.CompleteAsync();

			return true;
		}

		public async Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto)
		{
			var entity = new Actor
			{
				Name = actorCreateDto.Name,
				BirthYear = actorCreateDto.BirthYear,
			};

			unitOfWork.Actors.Add(entity);
			await unitOfWork.CompleteAsync();

			var actorDto = new ActorDto
			{
				Id = entity.Id,
				Name = entity.Name,
				BirthYear = entity.BirthYear
			};

			return actorDto;
		}

		public async Task<bool> DeleteActorAsync(int id)
		{
			var actor = await unitOfWork.Actors.GetAsync(id);

			if (actor == null)
			{
				return false;
			}

			unitOfWork.Actors.Remove(actor);
			await unitOfWork.CompleteAsync();

			return true;
		}

		public async Task<ActorDto?> GetActorByIdAsync(int id)
		{
			var entity = await unitOfWork.Actors.GetAsync(id);

			if (entity == null)
			{
				return null;
			}

			var reviewDto = new ActorDto
			{
				Id = entity.Id,
				Name = entity.Name,
				BirthYear = entity.BirthYear
			};

			return reviewDto;
		}

		public async Task<PagedResult<ActorDto>> GetActorsAsync(PagingParameters paging)
		{
			var actors = await unitOfWork.Actors.GetAllAsync(paging);

			var actorDtos = actors.Data
				.Select(a => new ActorDto
				{
					Id = a.Id,
					Name = a.Name,
					BirthYear = a.BirthYear
				})
				.ToList();

			return new PagedResult<ActorDto>
			{
				Data = actorDtos,
				Meta = actors.Meta
			};
		}

		public async Task<bool> UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto)
		{
			var entity = await unitOfWork.Actors.GetAsync(id);

			if (entity == null)
			{
				return false;
			}

			entity.Name = actorUpdateDto.Name;
			entity.BirthYear = actorUpdateDto.BirthYear;

			try
			{
				await unitOfWork.CompleteAsync();
			}
			catch (DbUpdateConcurrencyException)
			{
				throw;
			}

			return true;
		}
	}
}
