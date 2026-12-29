using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MarvelHub.API.Data;
using MarvelHub.API.Models;
using MarvelHub.API.DTOs;

namespace MarvelHub.API.Controllers;

[ApiController]
[Route("api/characters")]
public class CharactersController : ControllerBase
{
    private readonly AppDbContext _context;

    public CharactersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/characters


    [HttpGet]
    public async Task<ActionResult<PagedResponse<Character>>> GetAll(
        [FromQuery] string? name,
        [FromQuery] string? realName,
        [FromQuery] string? team,
        [FromQuery] bool? isHero,
        [FromQuery] bool? isAlive,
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

        var query = _context.Characters
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(c => c.Name.Contains(name));

        if (!string.IsNullOrWhiteSpace(realName))
            query = query.Where(c => c.RealName.Contains(realName));

        if (!string.IsNullOrWhiteSpace(team))
            query = query.Where(c => c.Team.Contains(team));

        if (isHero.HasValue)
            query = query.Where(c => c.IsHero == isHero.Value);

        if (isAlive.HasValue)
            query = query.Where(c => c.IsAlive == isAlive.Value);

        var totalRecords = await query.CountAsync();

        var characters = await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var response = new PagedResponse<Character>
        {
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize
            ),
            Data = characters
        };

        return Ok(response);
    }



    // GET: api/characters/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Character>> GetById(int id)
    {
        var character = await _context.Characters.FindAsync(id);

        if (character == null)
            return NotFound(new
            {
                message = "Personagem não encontrado."
            });

        return Ok(character);
    }

    // POST: api/characters
    [HttpPost]
    public async Task<ActionResult<Character>> Create(
        CharacterRequest request)
    {
        var character = new Character
        {
            Name = request.Name,
            RealName = request.RealName,
            Description = request.Description,
            Team = request.Team,
            Power = request.Power,
            IsHero = request.IsHero,
            IsAlive = request.IsAlive,
            CreatedAt = DateTime.UtcNow
        };

        _context.Characters.Add(character);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = character.Id },
            character
        );
    }

    // PUT: api/characters/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, CharacterRequest request)
    {
        var character = await _context.Characters.FindAsync(id);

        if (character == null)
            return NotFound(new
            {
                message = "Personagem não encontrado."
            });

        character.Name = request.Name;
        character.RealName = request.RealName;
        character.Description = request.Description;
        character.Team = request.Team;
        character.Power = request.Power;
        character.IsHero = request.IsHero;
        character.IsAlive = request.IsAlive;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/characters/1
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(
        int id, CharacterPatchRequest request)
    {
        var character = await _context.Characters.FindAsync(id);

        if (character == null)
            return NotFound(new
            {
                message = "Personagem não encontrado."
            });

        if (request.Name != null)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new
                {
                    message = "O nome não pode ser vazio."
                });

            character.Name = request.Name;
        }

        if (request.RealName != null)
            character.RealName = request.RealName;

        if (request.Description != null)
            character.Description = request.Description;

        if (request.Team != null)
            character.Team = request.Team;

        if (request.Power != null)
            character.Power = request.Power;

        if (request.IsHero.HasValue)
            character.IsHero = request.IsHero.Value;

        if (request.IsAlive.HasValue)
            character.IsAlive = request.IsAlive.Value;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/characters/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var character = await _context.Characters.FindAsync(id);

        if (character == null)
            return NotFound(new
            {
                message = "Personagem não encontrado."
            });

        _context.Characters.Remove(character);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}