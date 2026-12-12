using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages.Lists;

// Hazır liste detayı (herkese açık): /Lists/oscar, /Lists/tur/3, /Lists/yonetmen/Christopher Nolan, /Lists/donem/2010
public class CollectionModel : PageModel
{
    private readonly CuratedListService _curated;

    public CollectionModel(CuratedListService curated) => _curated = curated;

    public CuratedListDto List { get; set; } = null!;

    public async Task<IActionResult> OnGetAsync(string kind, string? key)
    {
        var list = await _curated.GetAsync(kind, key);
        if (list is null) return NotFound();

        List = list;
        return Page();
    }
}
