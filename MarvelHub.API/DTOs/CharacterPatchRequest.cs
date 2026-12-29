namespace MarvelHub.API.DTOs;

public class CharacterPatchRequest
{
    public string? Name { get; set; }

    public string? RealName { get; set; }

    public string? Description { get; set; }

    public string? Team { get; set; }

    public string? Power { get; set; }

    public bool? IsHero { get; set; }

    public bool? IsAlive { get; set; }
}