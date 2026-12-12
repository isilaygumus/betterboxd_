using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using betterboxd_web.Services;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Movies;

public class CreateModel : PageModel
{
    private readonly TmdbService _tmdb;
    private readonly MovieImportService _import;
    private readonly BetterboxdContext _context;

    public CreateModel(TmdbService tmdb, MovieImportService import, BetterboxdContext context)
    {
        _tmdb = tmdb;
        _import = import;
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    public List<TmdbMovie> Sonuclar { get; set; } = new();
    public Dictionary<int, int> VarOlanlar { get; set; } = new();
    public string? AramaHatasi { get; set; }

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }
    public async Task OnGetAsync()
    {
        if (string.IsNullOrWhiteSpace(Q)) return;

        try
        {
            Sonuclar = await _tmdb.SearchAsync(Q);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            AramaHatasi = "TMDB'ye ulaşılamadı, biraz sonra tekrar dene.";
            return;
        }

        var ids = Sonuclar.Select(s => s.Id).ToList();
        VarOlanlar = await _context.Movies
            .Where(m => m.TmdbId != null && ids.Contains(m.TmdbId.Value))
            .ToDictionaryAsync(m => m.TmdbId!.Value, m => m.Id);
    }

    public async Task<IActionResult> OnPostAddAsync(int tmdbId)
    {
        try
        {
            var (sonuc, film) = await _import.AddByTmdbIdAsync(tmdbId);
            
            switch(sonuc)
            {
                case TmdbAddResult.Added:
                    Message = $"\"{film!.Title}\" eklendi.";
                    break;
                case TmdbAddResult.AlreadyExists:
                    ErrorMessage = "Bu film zaten var.";
                    break;
                case TmdbAddResult.NotFound:
                    ErrorMessage = "Film bulunamadı.";
                    break;
                case TmdbAddResult.MissingData:
                    ErrorMessage = "Filmin bilgileri eksik, eklenemedi.";
                    break;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            ErrorMessage = "TMDB'ye ulaşılamadı.";
        }
        return RedirectToPage(new { q = Q });
    }
}
