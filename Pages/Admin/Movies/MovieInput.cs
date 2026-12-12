using System.ComponentModel.DataAnnotations;

namespace betterboxd_web.Pages.Admin.Movies;

public class MovieInput
{
    [Required(ErrorMessage = "Film adı zorunlu.")]
    [StringLength(150, ErrorMessage = "Film adı en fazla 150 karakter olabilir.")]
    [Display(Name = "Film adı")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Yönetmen zorunlu.")]
    [StringLength(100, ErrorMessage = "Yönetmen en fazla 100 karakter olabilir.")]
    [Display(Name = "Yönetmen")]
    public string Director { get; set; } = string.Empty;

    [Range(1888, 2100, ErrorMessage = "Yıl 1888 ile 2100 arasında olmalı.")]
    [Display(Name = "Yıl")]
    public int Year { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Bir tür seç.")]
    [Display(Name = "Tür")]
    public int GenreId { get; set; }

    [Range(typeof(decimal), "0", "5", ErrorMessage = "Puan 0 ile 5 arasında olmalı.")]
    [Display(Name = "Puan")]
    public decimal Rating { get; set; }

    [StringLength(300, ErrorMessage = "Afiş adresi en fazla 300 karakter olabilir.")]
    [Url(ErrorMessage = "Geçerli bir adres yaz (https://...).")]
    [Display(Name = "Afiş adresi")]
    public string? PosterUrl { get; set; }

    [StringLength(2000, ErrorMessage = "Açıklama en fazla 2000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Description { get; set; }
}
