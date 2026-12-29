using System.ComponentModel.DataAnnotations;

namespace MarvelHub.API.DTOs;

public class FavoriteRequest
{
    [Range(1, int.MaxValue)]
    public int UserId { get; set; }

    [Range(1, int.MaxValue)]
    public int? MovieId { get; set; }

    [Range(1, int.MaxValue)]
    public int? CharacterId { get; set; }
}