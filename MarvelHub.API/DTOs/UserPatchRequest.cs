using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class UserPatchRequest
{
    public string? Name { get; set; }

    [EmailAddress]
    public string? Email { get; set; }

    [MinLength(8)]
    public string? Password { get; set; }

    public bool? IsActive { get; set; }
}