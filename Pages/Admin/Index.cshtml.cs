using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;

    public IndexModel(BetterboxdContext context) => _context = context;

    public List<(string baslik, int sayi, string sayfa)> Kartlar { get; set; } = new();

    public async Task OnGetAsync()
    {
        Kartlar = new()
        {
            ("Film",      await _context.Movies.CountAsync(),  "/Admin/Movies/Index"),
            //("Kullanıcı", await _context.Users.CountAsync(),   "/Admin/Users/Index"),
            ("Yorum",     await _context.Reviews.CountAsync(), "/Admin/Reviews/Index"),
            //("Liste",     await _context.Lists.CountAsync(),   "/Admin/Lists/Index"),
        };
    }
}
