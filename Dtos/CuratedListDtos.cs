namespace betterboxd_web.Dtos;

// Herkesin görebildiği, filmlerden otomatik oluşan hazır listeler (Oscar, türler, yönetmenler, dönemler)
public class CuratedListDto
{
    public string Section { get; set; } = null!;     // Lists sayfasındaki başlık (ör. "Türler")
    public string Kind { get; set; } = null!;        // Adresteki tür: oscar, en-iyiler, tur, yonetmen, donem
    public string? Key { get; set; }                 // Adresteki anahtar (tür id, yönetmen adı, on yıl)
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public List<CuratedMovieDto> Movies { get; set; } = new();
}

public class CuratedMovieDto
{
    public int MovieId { get; set; }
    public string Title { get; set; } = null!;
    public string Director { get; set; } = null!;
    public int Year { get; set; }
    public decimal Rating { get; set; }
    public string? PosterUrl { get; set; }

    public string? Group { get; set; }   // Detay sayfasında ara başlık (ör. "96. Oscar · 2023 filmleri")
    public bool Winner { get; set; }     // Oscar kazananı
}
