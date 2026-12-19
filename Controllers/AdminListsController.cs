using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using betterboxd_web.Data;

namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/admin/lists")]
[Authorize(Policy = ("ApiAdmin"))]
public class AdminListsController : ControllerBase
{
    private readonly BetterboxdContext _context;
    public AdminListsController(BetterboxdContext context) => _context = context;

    public record AdminListDto(int Id, string Name, string? Description,
        string UserId, string UserName, int MovieCount, List<string> Movies, DateTime CreatedAt);

    [HttpGet]
    public async Task<List<AdminListDto>> GetAll([FromQuery] string? userId)
    {
        var query = _context.Lists.AsQueryable();
        if (!string.IsNullOrEmpty(userId))
            query = query.Where(l => l.UserId == userId);

        return await query
            .OrderByDescending(l => l.CreatedAt)
            .Select(l => new AdminListDto(
                l.Id,
                l.Name,
                l.Description,
                l.UserId,
                l.User.UserName ?? "?",
                l.ListMovies.Count,
                l.ListMovies.OrderBy(lm => lm.AddedAt).Select(lm => lm.Movie.Title).ToList(),
                l.CreatedAt))
            .ToListAsync();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var list = await _context.Lists.FindAsync(id);
        if (list is null) return NotFound(new { error = "Kullanıcı bulunamadı." });

        _context.Lists.Remove(list);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
