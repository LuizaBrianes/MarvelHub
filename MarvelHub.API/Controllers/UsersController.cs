using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MarvelHub.API.Data;
using MarvelHub.API.Models;
using MarvelHub.API.DTOs;

namespace MarvelHub.API.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    private readonly PasswordHasher<User> _passwordHasher = new();

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/users
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll()
    {
        var users = await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.Id)
            .ToListAsync();

        return Ok(users);
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetById(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public async Task<ActionResult<User>> Create(
        UserRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == email);

        if (emailExists)
            return Conflict(new
            {
                message = "Este e-mail já está cadastrado."
            });

        var user = new User
        {
            Name = request.Name,
            Email = email,
            Role = "User",
            IsActive = request.IsActive,
            CreatedAt = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user, request.Password
        );

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = user.Id },
            user
        );
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id, UserRequest request)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        var email = request.Email.Trim().ToLowerInvariant();

        var emailExists = await _context.Users
            .AnyAsync(u => u.Email == email && u.Id != id);

        if (emailExists)
            return Conflict(new
            {
                message = "Este e-mail já está cadastrado."
            });

        user.Name = request.Name;
        user.Email = email;
        user.IsActive = request.IsActive;

        user.PasswordHash = _passwordHasher.HashPassword(
            user, request.Password
        );

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PATCH: api/users/1
    [HttpPatch("{id:int}")]
    public async Task<IActionResult> Patch(
        int id, UserPatchRequest request)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        if (request.Name != null)
        {
            if (string.IsNullOrWhiteSpace(request.Name))
                return BadRequest(new
                {
                    message = "O nome não pode ser vazio."
                });

            user.Name = request.Name;
        }

        if (request.Email != null)
        {
            var email = request.Email.Trim().ToLowerInvariant();

            var emailExists = await _context.Users
                .AnyAsync(u => u.Email == email && u.Id != id);

            if (emailExists)
                return Conflict(new
                {
                    message = "Este e-mail já está cadastrado."
                });

            user.Email = email;
        }

        if (request.Password != null)
        {
            user.PasswordHash = _passwordHasher.HashPassword(
                user, request.Password
            );
        }

        if (request.IsActive.HasValue)
            user.IsActive = request.IsActive.Value;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            return NotFound(new
            {
                message = "Usuário não encontrado."
            });

        _context.Users.Remove(user);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}