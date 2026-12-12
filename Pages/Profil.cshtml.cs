using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages
{
    public class ProfilModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ListService _lists;
        private readonly WatchlistService _watchlist;

        public ProfilModel(SignInManager<IdentityUser> signInManager, ListService lists, WatchlistService watchlist)
        {
            _signInManager = signInManager;
            _lists = lists;
            _watchlist = watchlist;
        }


        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Bio { get; set; } = "";

        public List<string> FavoriteMovies { get; set; } = new();

        // Kullanıcının kendi listeleri ve izleme listesi sadece profilde görünür
        public List<ListSummaryDto> MyLists { get; set; } = new();
        public Dictionary<int, List<string>> ListPosters { get; set; } = new();
        public List<WatchlistItemDtos> Watchlist { get; set; } = new();

        // Liste silinince detay sayfasından gelen bildirim
        [TempData]
        public string? Message { get; set; }

        public async Task OnGetAsync()
        {
            Username = User.Identity?.Name ?? string.Empty;

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null) return;

            MyLists = await _lists.GetMineAsync(userId);
            ListPosters = await _lists.GetPreviewPostersAsync(userId);
            Watchlist = await _watchlist.GetAsync(userId);
        }

        public async Task<IActionResult> OnPostLogoutAsync()
        {
            await _signInManager.SignOutAsync();
            return RedirectToPage("/Index");
        }
    }
}