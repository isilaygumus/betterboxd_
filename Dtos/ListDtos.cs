using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Dtos;

public class ListSummaryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public int MovieCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ListDetailDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<ListMovieDto> Movies { get; set; } = new();
}

public class ListMovieDto
{
    public int MovieId { get; set; }
    public string Title { get; set; } = null!;
    public string Director { get; set; } = "";
    public int Year { get; set; }
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }
    public DateTime AddedAt { get; set; }
}

public class ListSaveDto
{
    [Required(ErrorMessage = "Liste adı zorunlu.")]
    [StringLength(100, ErrorMessage = "Liste adı en fazla 100 karakter olabilir.")]
    public string Name { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
    public string? Description { get; set; }
}