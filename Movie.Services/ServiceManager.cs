using Movie.Service.Contracts;

namespace Movie.Services
{
	public class ServiceManager : IServiceManager
	{
		public IMovieService MovieService => throw new NotImplementedException();

		public IActorService ActorService => throw new NotImplementedException();

		public IReviewService ReviewService => throw new NotImplementedException();
	}
}
