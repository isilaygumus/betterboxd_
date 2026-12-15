using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using betterboxd_web.Helpers;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Users;

public class IndexModel : PageModel
{
    private readonly BetterboxdContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public IndexModel(BetterboxdContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Row> UserRows { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    [TempData]
    public bool IsError { get; set; }

    public string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public record Row(string Id, string UserName, string Email, bool IsAdmin, int ReviewCount, int ListCount);

    public async Task OnGetAsync()
    {
        var query = _context.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(u => (u.UserName ?? "").ToLower().Contains(term) || (u.Email ?? "").ToLower().Contains(term));
        }

        var adminRoleId = await _context.Roles.Where(r => r.Name == "Admin").Select(r => r.Id).FirstOrDefaultAsync();

        UserRows = await query
            .OrderBy(u => u.UserName)
            .Select(u => new Row(
                u.Id,
                u.UserName ?? "?",
                u.Email ?? "",
                _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId),
                _context.Reviews.Count(r => r.UserId == u.Id),
                _context.Lists.Count(l => l.UserId == u.Id)))
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostMakeAdminAsync(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return Done("Kullanıcı bulunamadı.", true);

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
            await _userManager.AddToRoleAsync(user, "Admin");

        return Done($"{user.UserName} artık admin.");
    }

    public async Task<IActionResult> OnPostRemoveAdminAsync(string id)
    {
        if (id == CurrentUserId) return Done("Kendi admin yetkini kaldıramazsın.", true);

        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return Done("Kullanıcı bulunamadı.", true);

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1) return Done("Sistemde en az bir admin kalmalı.", true);
            await _userManager.RemoveFromRoleAsync(user, "Admin");
        }

        if (!await _userManager.IsInRoleAsync(user, "User"))
            await _userManager.AddToRoleAsync(user, "User");

        return Done($"{user.UserName} artık normal kullanıcı.");
    }

    public async Task<IActionResult> OnPostDeleteAsync(string id)
    {
        if (id == CurrentUserId) return Done("Kendi hesabını buradan silemezsin.", true);

        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return Done("Kullanıcı bulunamadı.", true);

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return Done("Admin bir kullanıcıyı silmeden önce admin yetkisini kaldır.", true);

        var movieIds = await _context.Reviews
            .Where(r => r.UserId == id)
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        var result = await _userManager.DeleteAsync(user);
        if (!result.Succeeded)
            return Done("Kullanıcı silinemedi: " + string.Join(" ", result.Errors.Select(e => e.Description)), true);

        foreach (var movieId in movieIds)
            await RatingHelper.UpdateMovieRatingAsync(_context, movieId);

        return Done($"{user.UserName} ve tüm içerikleri silindi.");
    }

    private IActionResult Done(string message, bool isError = false)
    {
        Message = message;
        IsError = isError;
        return RedirectToPage(new { Search });
    }
}