using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarvelHub.API.Data;
using MarvelHub.API.Models;
using MarvelHub.API.DTOs;

namespace MarvelHub.API.Controllers;

[ApiController]
[Route("api/favorites")]
public class FavoritesController : ControllerBase
{
    private readonly AppDbContext _context;

    public FavoritesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/favorites
    [HttpGet]
    public async Task<ActionResult<List<Favorite>>> GetAll()
    {
        var favorites = await _context.Favorites
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Movie)
            .Include(f => f.Character)
            .OrderBy(f => f.Id)
            .ToListAsync();

        return Ok(favorites);
    }

    // GET: api/favorites/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Favorite>> GetById(int id)
    {
        var favorite = await _context.Favorites
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Movie)
            .Include(f => f.Character)
            .FirstOrDefaultAsync(f => f.Id == id);

        if (favorite == null)
            return NotFound(new
            {
                message = "Favorito não encontrado."
            });

        return Ok(favorite);
    }

    // GET: api/favorites/user/1
    [HttpGet("user/{userId:int}")]
    public async Task<ActionResult<List<Favorite>>> GetByUser(
        int userId)
    {
        var userExists = await _context.Users
            .AnyAsync(u => u.Id == userId);

        if (!userExists)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        var favorites = await _context.Favorites
            .AsNoTracking()
            .Include(f => f.User)
            .Include(f => f.Movie)
            .Include(f => f.Character)
            .Where(f => f.UserId == userId)
            .OrderBy(f => f.Id)
            .ToListAsync();

        return Ok(favorites);
    }

    // POST: api/favorites
    [HttpPost]
    public async Task<ActionResult<Favorite>> Create(
        FavoriteRequest request)
    {
        // Validar o tipo de favorito
        if (request.MovieId.HasValue ==
            request.CharacterId.HasValue)
        {
            return BadRequest(new
            {
                message = "Informe somente um filme ou um personagem."
            });
        }

        // Validar usuário
        var user = await _context.Users
            .FindAsync(request.UserId);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        Movie? movie = null;
        Character? character = null;

        // Validar filme
        if (request.MovieId.HasValue)
        {
            movie = await _context.Movies
                .FindAsync(request.MovieId.Value);

            if (movie == null)
                return NotFound(new
                {
                    message = "Filme não encontrado."
                });
        }

        // Validar personagem
        if (request.CharacterId.HasValue)
        {
            character = await _context.Characters
                .FindAsync(request.CharacterId.Value);

            if (character == null)
                return NotFound(new
                {
                    message = "Personagem não encontrado."
                });
        }

        // Validar duplicidade
        var favoriteExists = await _context.Favorites
            .AnyAsync(f =>
                f.UserId == request.UserId &&
                f.MovieId == request.MovieId &&
                f.CharacterId == request.CharacterId
            );

        if (favoriteExists)
            return Conflict(new
            {
                message = "Este item já está nos favoritos do usuário."
            });

        var favorite = new Favorite
        {
            UserId = request.UserId,
            MovieId = request.MovieId,
            CharacterId = request.CharacterId,
            User = user,
            Movie = movie,
            Character = character,
            CreatedAt = DateTime.UtcNow
        };

        _context.Favorites.Add(favorite);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = favorite.Id },
            favorite
        );
    }

    // DELETE: api/favorites/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var favorite = await _context.Favorites.FindAsync(id);

        if (favorite == null)
            return NotFound(new
            {
                message = "Favorito não encontrado."
            });

        _context.Favorites.Remove(favorite);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}