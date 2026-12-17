using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Dtos;

// API'den dönen film (mobilin okuduğu JSON alanlarıyla aynı)
public class MovieDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Director { get; set; } = null!;
    public int Year { get; set; }
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }
    public string Genre { get; set; } = null!;
}

// POST ve PUT isteklerinde gönderilen alanlar
public class MovieSaveDto
{
    [Required(ErrorMessage = "Film adı zorunludur.")]
    [StringLength(150, ErrorMessage = "Film adı en fazla 150 karakter olabilir.")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "Yönetmen zorunludur.")]
    [StringLength(100, ErrorMessage = "Yönetmen adı en fazla 100 karakter olabilir.")]
    public string Director { get; set; } = null!;

    [Range(1888, 2100, ErrorMessage = "Yıl 1888 ile 2100 arasında olmalı.")]
    public int Year { get; set; }

    [Range(0.0, 5.0, ErrorMessage = "Puan 0 ile 5 arasında olmalı.")]
    public decimal Rating { get; set; }

    [StringLength(300, ErrorMessage = "Afiş adresi en fazla 300 karakter olabilir.")]
    public string? PosterUrl { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir tür seçin.")]
    public int GenreId { get; set; }
}