using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Dtos;

public class GenreDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int MovieCount { get; set; }
}

public class GenreSaveDto
{
    [Required(ErrorMessage = "Tür adı zorunludur.")]
    [StringLength(50, ErrorMessage  = "Tür adı en fazla 50 karakter olabilir.")]
    public string Name { get; set; } = null!;
}