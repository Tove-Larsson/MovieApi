using Movie.Core.DomainContracts;
using Movie.Core.Dtos;
using Movie.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Movie.Services
{
	internal class ActorService(IUnitOfWork unitOfWork) : IActorService
	{
		public Task<bool> AddActorToMovieAsync(int movieId, int actorId)
		{
			throw new NotImplementedException();
		}

		public Task<bool> AddMovieActorAsync(int movieId, MovieActorCreateDto movieActorCreateDto)
		{
			throw new NotImplementedException();
		}

		public Task<ActorDto> CreateActorAsync(ActorCreateDto actorCreateDto)
		{
			throw new NotImplementedException();
		}

		public Task<bool> DeleteActorAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<ActorDto?> GetActorByIdAsync(int id)
		{
			throw new NotImplementedException();
		}

		public Task<IEnumerable<ActorDto>> GetActorsAsync()
		{
			throw new NotImplementedException();
		}

		public Task<bool> UpdateActorAsync(int id, ActorUpdateDto actorUpdateDto)
		{
			throw new NotImplementedException();
		}
	}
}
