using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages.Watchlist;

public class IndexModel : PageModel
{
    private readonly WatchlistService _watchlist;

    public IndexModel(WatchlistService watchlist) => _watchlist = watchlist;

    public List<WatchlistItemDtos> Items { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> OnGetAsync()
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        Items = await _watchlist.GetAsync(userId);
        return Page();
    }

    public async Task<IActionResult> OnPostRemoveAsync(int movieId)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        var result = await _watchlist.RemoveAsync(userId, movieId);

        if (result == WatchlistResult.Ok)
            Message = "Film izleme listenden çıkarıldı.";
        else
            ErrorMessage = "Bu film izleme listende değil.";

        return RedirectToPage();
    }
}