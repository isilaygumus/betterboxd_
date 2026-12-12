using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;

    public IndexModel(BetterboxdContext context) => _context = context;

    public int FilmSayisi { get; set; }
    public int TurSayisi { get; set; }
    public int KullaniciSayisi { get; set; }
    public int YorumSayisi { get; set; }

    public async Task OnGetAsync()
    {
        FilmSayisi = await _context.Movies.CountAsync();
        TurSayisi = await _context.Genres.CountAsync();
        KullaniciSayisi = await _context.Users.CountAsync();
        YorumSayisi = await _context.Reviews.CountAsync();
    }
}
