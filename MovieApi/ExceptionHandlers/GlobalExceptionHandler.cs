using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Movie.Core.Exceptions;

namespace MovieApi.ExceptionHandlers
{
	public class GlobalExceptionHandler : IExceptionHandler
	{
		public async ValueTask<bool> TryHandleAsync(
			HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
		{
			int? statusCode = exception switch
			{
				BadRequestException => StatusCodes.Status400BadRequest,
				ConflictException => StatusCodes.Status409Conflict,
				_ => null
			};

			if (statusCode == null)
			{
				return false;
			}

			var problemDetails = new ProblemDetails
			{
				Status = statusCode,
				Title = exception switch
				{
					BadRequestException => "Bad request",
					ConflictException => "Conflict",
					_ => "Error"
				},
				Detail = exception.Message
			};

			httpContext.Response.StatusCode = statusCode.Value;
			await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);

			return true;
		}
	}
}
