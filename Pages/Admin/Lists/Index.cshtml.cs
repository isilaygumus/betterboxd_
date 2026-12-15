using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Lists;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;
    public IndexModel(BetterboxdContext context) => _context = context;

    [BindProperty(SupportsGet = true)]
    public string? UserId { get; set; }

    public List<Row> ListRows { get; set; } = new();
    public List<SelectListItem> UserOptions { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public record Row(int Id, string Name, string? Description, string UserName, int MovieCount, List<string> Movies, DateTime CreatedAt);

    public async Task OnGetAsync()
    {
        var query = _context.Lists.AsQueryable();
        if (!string.IsNullOrEmpty(UserId))
            query = query.Where(l => l.UserId == UserId);

        ListRows = await query
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new Row(
                l.Id,
                l.Name,
                l.Description,
                l.User.UserName ?? "?",
                l.ListMovies.Count,
                l.ListMovies.OrderBy(lm => lm.AddedAt).Select(lm => lm.Movie.Title).ToList(),
                l.CreatedAt))
            .ToListAsync();

        var users = await _context.Lists
            .GroupBy(l => new {l.UserId, l.User.UserName})
            .Select(g => new {g.Key.UserId, g.Key.UserName, Count = g.Count() })
            .OrderBy(u => u.UserName)
            .ToListAsync();

        UserOptions = users
            .Select(u => new SelectListItem($"{u.UserName} ({u.Count})", u.UserId, u.UserId == UserId))
            .ToList();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var list = await _context.Lists.FindAsync(id);
        if (list is null)
        {
            Message = "Liste bulunamadı.";
            return RedirectToPage(new { UserId });
        }

        _context.Lists.Remove(list);
        await _context.SaveChangesAsync();

        Message = $"\"{list.Name}\" listesi silindi.";
        return RedirectToPage(new { UserId });
    }
}