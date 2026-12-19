using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.Internal;


namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Policy = "ApiAdmin")]
public class AdminUsersController : ControllerBase
{
    private readonly BetterboxdContext _context;
    private readonly UserManager<IdentityUser> _userManager;

    public AdminUsersController(BetterboxdContext context, UserManager<IdentityUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    public record AdminUserDto(string Id, string UserName, string Email, bool isAdmin, bool IsMe, int ReviewCount, int ListCount);

    [HttpGet]
    public async Task<List<AdminUserDto>> GetAll([FromQuery] string? search)
    {
        var query = _context.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(u => (u.UserName ?? "").ToLower().Contains(term) || (u.Email ?? "").ToLower().Contains(term));
        }

        var adminRoleId = await _context.Roles.Where(r => r.Name == "Admin").Select(r => r.Id).FirstOrDefaultAsync();
        var me = CurrentUserId;

        return await query
            .OrderBy(u => u.UserName)
            .Select(u => new AdminUserDto(
                u.Id,
                u.UserName ?? "?",
                u.Email ?? "?",
                _context.UserRoles.Any(ur => ur.UserId == u.Id && ur.RoleId == adminRoleId),
                u.Id == me,
                _context.Reviews.Count(r => r.UserId == u.Id),
                _context.Lists.Count(l => l.UserId == u.Id)))
            .ToListAsync();
    }

    [HttpPost("{id}/admin")]
    public async Task<IActionResult> MakeAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound(new { error = "Kullanıcı bulunamadı." });

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
            await _userManager.AddToRoleAsync(user, "Admin");

        return NoContent();
    }

    [HttpDelete("{id}/admin")]
    public async Task<IActionResult> RemoveAdmin(string id)
    {
        if (id == CurrentUserId) return BadRequest(new { error = "Kendi admin yetkini kaldıramazsın." });

        var user = await _userManager.FindByIdAsync(id);

        if (user is null) return NotFound(new { error = "Kullanıcı bulunamadı." });

        if (await _userManager.IsInRoleAsync(user, "Admin"))
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            if (admins.Count <= 1) return BadRequest(new { error = "Sistemde en az bir admin kalmalı." });

            await _userManager.RemoveFromRoleAsync(user, "Admin");
        }

        if (!await _userManager.IsInRoleAsync(user, "Admin"))
            await _userManager.AddToRoleAsync(user, "Admin");
        
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        if (id == CurrentUserId) return BadRequest(new { error = "Kendi hesabını buradan silemezsin." });

        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return NotFound(new { error = "Kullanıcı bulunamadı." });

        if (await _userManager.IsInRoleAsync(user, "Admin"))
            return BadRequest(new { error = "Admin olan bir kullanıcıyı silmeden önce admin yetkisini kaldır." });

        var movieIds = await _context.Reviews
            .Where(r => r.UserId == id)
            .Select(r => r.MovieId)
            .Distinct()
            .ToListAsync();

        var result = await _userManager.DeleteAsync(user);

        if (!result.Succeeded)
            return BadRequest(new { error = "Kullanıcı silinemedi" + string.Join(" ", result.Errors.Select(e => e.Description)) });

        foreach (var movieId in movieIds)
            await RatingHelper.UpdateMovieRatingAsync(_context, movieId);

        return NoContent();
    }
}
