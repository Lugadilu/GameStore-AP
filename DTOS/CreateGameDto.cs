using System.ComponentModel.DataAnnotations;

namespace GameStore.Ap.DTOS;

public record CreateGameDto(

    [Required][StringLength(50, MinimumLength = 1)]
    string Name,
    [Range(1, 50)]
    int GenreId,
    [Range(1, 100.00)]
    decimal Price,
    DateOnly ReleaseDate
);

