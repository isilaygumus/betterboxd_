using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using betterboxd_web.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Reviews;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;

    public IndexModel(BetterboxdContext context) => _context = context;

    [BindProperty(SupportsGet = true)]
    public int? MovieId { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public string? UserId { get; set; }

    public List<Satir> Yorumlar { get; set; } = new();
    public List<SelectListItem> FilmSecenekleri { get; set; } = new();
    public List<SelectListItem> KullaniciSecenekleri { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public record Satir(int Id, int MovieId, string FilmAdi, string KullaniciAdi, decimal Puan, string? Yorum, DateTime Tarih);

    public async Task OnGetAsync()
    {
        var sorgu = _context.Reviews.AsQueryable();
        if (MovieId.HasValue)
            sorgu = sorgu.Where(r => r.MovieId == MovieId.Value);
        if (!string.IsNullOrEmpty(UserId))
            sorgu = sorgu.Where(r => r.UserId == UserId);

        Yorumlar = await sorgu
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new Satir(r.Id, r.MovieId, r.Movie.Title,
                                   r.User.UserName ?? "?", r.Rating, r.Comment, r.CreatedAt))
            .ToListAsync();

        var filmler = await _context.Reviews
            .GroupBy(r => new { r.MovieId, r.Movie.Title })
            .Select(g => new { g.Key.MovieId, g.Key.Title, Sayi = g.Count() })
            .OrderBy(f => f.Title)
            .ToListAsync();

        FilmSecenekleri = filmler
            .Select(f => new SelectListItem($"{f.Title} ({f.Sayi})", f.MovieId.ToString(), f.MovieId == MovieId))
            .ToList();

        var kullanicilar = await _context.Reviews
            .GroupBy(r => new { r.UserId, r.User.UserName })
            .Select(g => new { g.Key.UserId, g.Key.UserName, Sayi = g.Count() })
            .OrderBy(k => k.UserName)
            .ToListAsync();

        KullaniciSecenekleri = kullanicilar
            .Select(k => new SelectListItem($"{k.UserName} ({k.Sayi})", k.UserId, k.UserId == UserId))
            .ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var yorum = await _context.Reviews.FindAsync(id);
        if (yorum is null)
        {
            Message = "Yorum bulunamadı.";
            return RedirectToPage(new { MovieId, UserId });
        }

        var filmId = yorum.MovieId;
        _context.Reviews.Remove(yorum);
        await _context.SaveChangesAsync();

        await RatingHelper.UpdateMovieRatingAsync(_context, filmId);

        Message = "Yorum silindi.";
        return RedirectToPage(new { MovieId, UserId });
    }
}
