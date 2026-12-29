using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class MovieRequest
{
	[Required]
	public string Title { get; set; } = string.Empty;

	public string Description { get; set; } = string.Empty;

	[Range(1900, 2100)]
	public int ReleaseYear { get; set; }

	[Range(1, 20)]
	public int Phase { get; set; }

	[Range(1, 600)]
	public int DurationMinutes { get; set; }

	public string Director { get; set; } = string.Empty;

	public bool IsReleased { get; set; }
}