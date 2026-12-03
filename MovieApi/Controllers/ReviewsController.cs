using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Movie.Core.Models;
using Movie.Core.Dtos;
using Movie.Core.DomainContracts;

[Route("api/[controller]")]
[ApiController]
public class ReviewsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ReviewsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // GET: api/Reviews
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReview()
    {
        var reviews = await _unitOfWork.Reviews.GetAllAsync();

        var reviewDtos = reviews
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating,
            })
            .ToList();
     

        return reviewDtos;
    }

    // GET: api/Reviews/5
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetReview(int id)
    {
        var entity = await _unitOfWork.Reviews.GetAsync(id);

		if (entity == null)
		{
			return NotFound();
		}

		var reviewDto = new ReviewDto
        {
            Id = entity.Id,
            ReviewerName = entity.ReviewerName,
            Comment = entity.Comment,
            Rating = entity.Rating,
        };

        return reviewDto;
    }

    // PUT: api/Reviews/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReview(int id, ReviewUpdateDto reviewUpdateDto)
    {
        var entity = await _unitOfWork.Reviews.GetAsync(id);

        if (entity == null)
        {
            return NotFound();
        }

        entity.ReviewerName = reviewUpdateDto.ReviewerName;
        entity.Comment = reviewUpdateDto.Comment;
        entity.Rating = reviewUpdateDto.Rating;

        try
        {
            await _unitOfWork.CompleteAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict();
        }

        return NoContent();
    }

    // DELETE: api/Reviews/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReview(int id)
    {
		var review = await _unitOfWork.Reviews.GetAsync(id);
		if (review == null)
		{
			return NotFound();
		}

		_unitOfWork.Reviews.Remove(review);
		await _unitOfWork.CompleteAsync();

		return NoContent();
	}

    // GET /api/movies/{movieId}/reviews
    [HttpGet("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<IEnumerable<ReviewDto>>> GetReviewsForMovie(int movieId)
    {
        var movieExists = await _unitOfWork.Movies.AnyAsync(movieId);

        if (!movieExists)
        {
            return NotFound();
        }
		
        var reviews = await _unitOfWork.Reviews.ByMovieAsync(movieId);
        
        var reviewDtos = reviews
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                ReviewerName = r.ReviewerName,
                Comment = r.Comment,
                Rating = r.Rating
            })
            .ToList();

		return reviewDtos;
    }

    // POST /api/movies/{movieId}/reviews
    [HttpPost("~/api/movies/{movieId}/reviews")]
    public async Task<ActionResult<ReviewDto>> PostReviewToMovie(int movieId, ReviewCreateDto reviewCreateDto)
    {
		var movieExist = await _unitOfWork.Movies.AnyAsync(movieId);

		if (!movieExist)
		{
			return NotFound();
		}

        var entity = new Review
        {
            ReviewerName = reviewCreateDto.ReviewerName,
            Comment = reviewCreateDto.Comment,
            Rating = reviewCreateDto.Rating,
            MovieId = movieId
        };

        _unitOfWork.Reviews.Add(entity);
        await _unitOfWork.CompleteAsync();

        var reviewDto = new ReviewDto
        {
            Id = entity.Id,
            ReviewerName = entity.ReviewerName,
            Comment = entity.Comment,
            Rating = entity.Rating,
        };

        return CreatedAtAction(nameof(GetReview), new { id = reviewDto.Id }, reviewDto);
	}
}
