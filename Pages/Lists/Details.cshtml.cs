using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages.Lists;

public class DetailsModel : PageModel
{
    private readonly ListService _lists;

    public DetailsModel(ListService lists) => _lists = lists;

    public ListDetailDto List { get; set; } = null!;

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        var (result, list) = await _lists.GetByIdAsync(userId, id);

        // Başkasının listesi de "bulunamadı" sayılır
        if (result != ListResult.Ok) return NotFound();

        List = list!;
        return Page();
    }

    public async Task<IActionResult> OnPostRemoveMovieAsync(int id, int movieId)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        var result = await _lists.RemoveMovieAsync(userId, id, movieId);

        switch (result)
        {
            case ListResult.ListNotFound:
            case ListResult.Forbidden:
                return NotFound();
            case ListResult.MovieNotInList:
                ErrorMessage = "Bu film listede değil.";
                break;
            default:
                Message = "Film listeden çıkarıldı.";
                break;
        }

        return RedirectToPage(new { id });
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        var result = await _lists.DeleteAsync(userId, id);
        if (result != ListResult.Ok) return NotFound();

        Message = "Liste silindi.";
        return RedirectToPage("/Profil");
    }
}
