using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class ReviewPatchRequest
{
    [Range(1, 5)]
    public int? Rating { get; set; }

    [MaxLength(500)]
    public string? Comment { get; set; }
}