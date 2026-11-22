using betterboxd_web.Data;
using System.Text.RegularExpressions;
using betterboxd_web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages;

public class SearchModel : PageModel
{
    private readonly BetterboxdContext _context;

    public SearchModel(BetterboxdContext context) => _context = context;

    // Adres çubuğundaki ?q=... değeri
    [BindProperty(SupportsGet = true)]
    public string? Q { get; set; }

    public List<Movie> Results { get; set; } = new();

    public async Task OnGetAsync()
    {
        if (string.IsNullOrWhiteSpace(Q)) return;

        Results = await Ara(Q).ToListAsync();
    }

    // Yazarken açılan öneri listesi için: /Search?handler=Oneri&q=...
    public async Task<JsonResult> OnGetOneriAsync()
    {
        if (string.IsNullOrWhiteSpace(Q)) return new JsonResult(Array.Empty<object>());

        var filmler = await Ara(Q).Take(6).ToListAsync();

        return new JsonResult(filmler.Select(m => new
        {
            m.Title,
            m.Year,
            m.Director,
            m.PosterUrl,
            Url = Url.Page("/Movies/Details", new { id = m.Id })
        }));
    }

    // Film adında veya yönetmen adında arar (büyük/küçük harf duyarsız).
    // Yazılanın ilk 2 harfi bir kelimenin ilk 2 harfi olmalı, gerisi o kelimenin içinde geçebilir.
    // Ör. "ay" → "Aynı" bulunur, "Hayatta" bulunmaz; "kaş" → "Kaçışı" bulunur (ka...ş).
    // Önce adı aranan kelimeyle başlayan filmler, sonra puana göre sıralanır.
    private IQueryable<Movie> Ara(string q)
    {
        q = q.Trim();
        var ilkIki = Regex.Escape(q[..Math.Min(2, q.Length)]);
        var geri = Regex.Escape(q[Math.Min(2, q.Length)..]);

        // (^|\s) = kelime başı, \S* = aynı kelimenin içinde araya giren harfler
        var desen = $@"(^|\s){ilkIki}\S*{geri}";
        var basta = $"{q}%";

        return _context.Movies
            .Where(m => Regex.IsMatch(m.Title, desen, RegexOptions.IgnoreCase)
                     || Regex.IsMatch(m.Director, desen, RegexOptions.IgnoreCase))
            .OrderByDescending(m => EF.Functions.ILike(m.Title, basta))
            .ThenByDescending(m => m.Rating);
    }
}
