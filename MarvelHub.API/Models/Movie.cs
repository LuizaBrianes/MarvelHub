namespace MarvelHub.API.Models;

public class Movie
{
	public int Id { get; set; }

	public string Title { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	public int ReleaseYear { get; set; }

	public int Phase { get; set; }

	public int DurationMinutes { get; set; }

	public string Director { get; set; } = string.Empty;

	public bool IsReleased { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}