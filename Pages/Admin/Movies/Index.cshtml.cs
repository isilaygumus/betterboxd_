using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Movies;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;

    public IndexModel(BetterboxdContext context) => _context = context;

    public List<Movie> Movies { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Movies = await _context.Movies
            .Include(m => m.Genre)
            .OrderBy(m => m.Title)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var film = await _context.Movies.FindAsync(id);
        if (film is null)
        {
            Message = "Film bulunamadı.";
            return RedirectToPage();
        }

        _context.Movies.Remove(film);
        await _context.SaveChangesAsync();

        Message = $"\"{film.Title}\" silindi.";
        return RedirectToPage();
    }
}
