using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarvelHub.API.Data;
using MarvelHub.API.Models;
using MarvelHub.API.DTOs;

namespace MarvelHub.API.Controllers;

[ApiController]
[Route("api/reviews")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/reviews
    [HttpGet]
    public async Task<ActionResult<List<Review>>> GetAll()
    {
        var reviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Movie)
            .OrderBy(r => r.Id)
            .ToListAsync();

        return Ok(reviews);
    }

    // GET: api/reviews/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Review>> GetById(int id)
    {
        var review = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Movie)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null)
            return NotFound(new
            {
                message = "Avaliação não encontrada."
            });

        return Ok(review);
    }

    // GET: api/reviews/movie/1
    [HttpGet("movie/{movieId:int}")]
    public async Task<ActionResult<List<Review>>> GetByMovie(
        int movieId)
    {
        var movieExists = await _context.Movies
            .AnyAsync(m => m.Id == movieId);

        if (!movieExists)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        var reviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Movie)
            .Where(r => r.MovieId == movieId)
            .OrderBy(r => r.Id)
            .ToListAsync();

        return Ok(reviews);
    }

    // GET: api/reviews/user/1
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<Review>>> GetByUser(
        int userId)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId);

        if (!userExists)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        var reviews = await _context.Reviews
            .AsNoTracking()
            .Include(r => r.User)
            .Include(r => r.Movie)
            .Where(r => r.UserId == userId)
            .OrderBy(r => r.Id)
            .ToListAsync();

        return Ok(reviews);
    }

    // POST: api/reviews
    [HttpPost]
    public async Task<ActionResult<Review>> Create(
        ReviewRequest request)
    {
        var user = await _context.Users
            .FindAsync(request.UserId);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        var movie = await _context.Movies
            .FindAsync(request.MovieId);

        if (movie == null)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        var reviewExists = await _context.Reviews
            .AnyAsync(r =>
                r.UserId == request.UserId &&
                r.MovieId == request.MovieId
            );

        if (reviewExists)
            return Conflict(new
            {
                message = "O usuário já avaliou este filme."
            });

        var review = new Review
        {
            UserId = request.UserId,
            MovieId = request.MovieId,
            Rating = request.Rating,
            Comment = request.Comment,
            User = user,
            Movie = movie,
            CreatedAt = DateTime.UtcNow
        };

        _context.Reviews.Add(review);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = review.Id },
            review
        );
    }

    // PUT: api/reviews/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, ReviewUpdateRequest request)
    {
        var review = await _context.Reviews.FindAsync(id);

        if (review == null)
            return NotFound(new
            {
                message = "Avaliação não encontrada."
            });

        review.Rating = request.Rating;
        review.Comment = request.Comment;
        review.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/reviews/1
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(
        int id, ReviewPatchRequest request)
    {
        var review = await _context.Reviews.FindAsync(id);

        if (review == null)
            return NotFound(new
            {
                message = "Avaliação não encontrada."
            });

        if (request.Rating == null &&
            request.Comment == null)
        {
            return BadRequest(new
            {
                message = "Informe ao menos um campo para atualizar."
            });
        }

        if (request.Comment != null)
        {
            if (string.IsNullOrWhiteSpace(request.Comment))
                return BadRequest(new
                {
                    message = "O comentário não pode ser vazio."
                });

            review.Comment = request.Comment;
        }

        if (request.Rating.HasValue)
            review.Rating = request.Rating.Value;

        review.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/reviews/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var review = await _context.Reviews.FindAsync(id);

        if (review == null)
            return NotFound(new
            {
                message = "Avaliação não encontrada."
            });

        _context.Reviews.Remove(review);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}