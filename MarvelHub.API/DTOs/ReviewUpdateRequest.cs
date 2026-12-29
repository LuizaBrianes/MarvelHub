using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class ReviewUpdateRequest
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [Required]
    [MaxLength(500)]
    public string Comment { get; set; } = string.Empty;
}