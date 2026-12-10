using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/admin/import")]
public class ImportController : ControllerBase
{
    private readonly MovieImportService _import;

    public ImportController(MovieImportService import) => _import = import;

    // POST /api/admin/import/tmdb?pages=3  (sayfa başına 20 film, en fazla 10 sayfa)
    [Authorize(Policy = "ApiAdmin")]
    [HttpPost("tmdb")]
    public async Task<IActionResult> ImportFromTmdb([FromQuery] int pages = 1)
    {
        var (added, skipped) = await _import.ImportPopularAsync(pages);
        return Ok(new { added, skipped });
    }
}