
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;

using MarvelHub.API.Data;
using MarvelHub.API.Models;
using MarvelHub.API.DTOs;

namespace MarvelHub.API.Controllers;

[ApiController]
[Route("api/movies")]
public class MoviesController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<MoviesController> _logger;

    public MoviesController(
        AppDbContext context,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<MoviesController> logger)
    {
        _context = context;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    // GET: api/movies
    [HttpGet]
    public async Task<ActionResult<PagedResponse<Movie>>> GetAll(
        [FromQuery] string? title,
        [FromQuery] int? year,
        [FromQuery] int? phase,
        [FromQuery] bool? isReleased,
        [FromQuery] string? director,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new
            {
                message = "Informe uma página válida e pageSize entre 1 e 100."
            });
        }

        var query = _context.Movies
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(title))
            query = query.Where(m => m.Title.Contains(title));

        if (year.HasValue)
            query = query.Where(m => m.ReleaseYear == year.Value);

        if (phase.HasValue)
            query = query.Where(m => m.Phase == phase.Value);

        if (isReleased.HasValue)
            query = query.Where(m => m.IsReleased == isReleased.Value);

        if (!string.IsNullOrWhiteSpace(director))
            query = query.Where(m => m.Director.Contains(director));

        var totalRecords = await query.CountAsync();

        var movies = await query
            .OrderBy(m => m.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var response = new PagedResponse<Movie>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize
            ),
            Data = movies
        };

        return Ok(response);
    }

    // GET: api/movies/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Movie>> GetById(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        return Ok(movie);
    }

    // POST: api/movies
    [HttpPost]
    public async Task<ActionResult<Movie>> Create(
        MovieRequest request)
    {
        var movie = new Movie
        {
            Title = request.Title,
            Description = request.Description,
            ReleaseYear = request.ReleaseYear,
            Phase = request.Phase,
            DurationMinutes = request.DurationMinutes,
            Director = request.Director,
            IsReleased = request.IsReleased,
            CreatedAt = DateTime.UtcNow
        };

        _context.Movies.Add(movie);

        await _context.SaveChangesAsync();

        // Enviar webhook após salvar o filme
        await SendMovieCreatedWebhook(movie);

        return CreatedAtAction(
            nameof(GetById),
            new { id = movie.Id },
            movie
        );
    }

    // PUT: api/movies/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, MovieRequest request)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        movie.Title = request.Title;
        movie.Description = request.Description;
        movie.ReleaseYear = request.ReleaseYear;
        movie.Phase = request.Phase;
        movie.DurationMinutes = request.DurationMinutes;
        movie.Director = request.Director;
        movie.IsReleased = request.IsReleased;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/movies/1
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(
        int id, MoviePatchRequest request)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        if (request.Title != null)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                return BadRequest(new
                {
                    message = "O título não pode ser vazio."
                });

            movie.Title = request.Title;
        }

        if (request.Description != null)
            movie.Description = request.Description;

        if (request.ReleaseYear.HasValue)
            movie.ReleaseYear = request.ReleaseYear.Value;

        if (request.Phase.HasValue)
            movie.Phase = request.Phase.Value;

        if (request.DurationMinutes.HasValue)
            movie.DurationMinutes = request.DurationMinutes.Value;

        if (request.Director != null)
            movie.Director = request.Director;

        if (request.IsReleased.HasValue)
            movie.IsReleased = request.IsReleased.Value;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/movies/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var movie = await _context.Movies.FindAsync(id);

        if (movie == null)
            return NotFound(new
            {
                message = "Filme não encontrado."
            });

        _context.Movies.Remove(movie);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // Envio do evento movie.created
    private async Task SendMovieCreatedWebhook(Movie movie)
    {
        var webhookUrl = _configuration["Webhook:Url"];

        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            _logger.LogWarning(
                "URL do webhook não configurada."
            );

            return;
        }

        var payload = new
        {
            @event = "movie.created",
            timestamp = DateTime.UtcNow,
            data = new
            {
                movie.Id,
                movie.Title,
                movie.ReleaseYear,
                movie.Phase,
                movie.Director,
                movie.IsReleased
            }
        };

        try
        {
            var client = _httpClientFactory.CreateClient("Webhook");

            var response = await client.PostAsJsonAsync(
                webhookUrl,
                payload
            );

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "Webhook retornou o status HTTP {StatusCode}.",
                    (int)response.StatusCode
                );
            }
            else
            {
                _logger.LogInformation(
                    "Webhook movie.created enviado com sucesso para o filme {MovieId}.",
                    movie.Id
                );
            }
        }
        catch (Exception ex) when (
            ex is HttpRequestException ||
            ex is TaskCanceledException)
        {
            _logger.LogError(
                ex,
                "Não foi possível enviar o webhook do filme {MovieId}.",
                movie.Id
            );
        }
    }
}
