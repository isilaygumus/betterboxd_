using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages.Lists;

// Herkese açık: giriş yapmadan da hazır listeler görünür.
// Kullanıcının kendi listeleri ve izleme listesi Profil sayfasında.
public class IndexModel : PageModel
{
    private readonly CuratedListService _curated;

    public IndexModel(CuratedListService curated) => _curated = curated;

    public List<CuratedListDto> Lists { get; set; } = new();

    public async Task OnGetAsync()
    {
        Lists = await _curated.GetAllAsync();
    }
}
