using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class UserRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}