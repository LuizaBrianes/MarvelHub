namespace MarvelHub.API.Models;

public class Character
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string RealName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Team { get; set; } = string.Empty;

    public string Power { get; set; } = string.Empty;

    public bool IsHero { get; set; }

    public bool IsAlive { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}