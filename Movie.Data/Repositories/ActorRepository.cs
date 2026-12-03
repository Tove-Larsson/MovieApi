using Microsoft.EntityFrameworkCore;
using Movie.Core.DomainContracts;
using Movie.Core.Models;

namespace Movie.Data.Repositories
{
	internal class ActorRepository(MovieApiContext context) : IActorRepository
	{
		public void Add(Actor actor)
		{
			context.Actors.Add(actor);
		}

		public async Task<bool> AnyAsync(int id)
		{
			return await context.Actors.AnyAsync(a => a.Id == id);
		}

		public async Task<IEnumerable<Actor>> GetAllAsync()
		{
			return await context.Actors.ToListAsync();
		}

		public async Task<Actor?> GetAsync(int id)
		{
			return await context.Actors.SingleOrDefaultAsync(a => a.Id == id);
		}

		public void Remove(Actor actor)
		{
			context.Actors.Remove(actor);
		}

		public void Update(Actor actor)
		{
			context.Actors.Update(actor);
		}
	}
}
