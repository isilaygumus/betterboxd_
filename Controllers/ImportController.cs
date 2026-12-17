using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using betterboxd_web.Data;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/admin/import")]
[Authorize(Policy = "ApiAdmin")]
public class ImportController : ControllerBase
{
    private readonly MovieImportService _import;
    private readonly BetterboxdContext _context;
    private readonly TmdbService _tmdb;

    public ImportController(MovieImportService import, BetterboxdContext context, TmdbService tmdb)
    {
        _import = import;
        _context = context;
        _tmdb = tmdb;
    }

    public record TmdbSearchResultDto(int TmdbId, string Title, int? Year, string? PoserUrl, int? ExistingMovieId);


    // POST /api/admin/import/tmdb?pages=3  
    [HttpPost("tmdb")]
    public async Task<IActionResult> ImportFromTmdb([FromQuery, Range(1, 30, ErrorMessage = "Sayfa sayısı 1 ile 30 arasında olmalı.")] int pages = 1)
    {
        var (added, skipped) = await _import.ImportPopularAsync(pages);
        return Ok(new { added, skipped });
    }

    // GET /api/admin/import/tmdb/search?q=inception
    [HttpGet("tmdb/search")]
    public async Task<ActionResult<List<TmdbSearchResultDto>>> Search(
        [FromQuery, Required(ErrorMessage =  "Aranacak film adını girin."),
         StringLength(150, ErrorMessage = "Arama en fazla 150 karakter olabilir.")] string q)
    {
        List<TmdbMovie> results;
        try
        {
            results = await _tmdb.SearchAsync(q);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new { error = "TMDB'ye ulaşılamadı, biraz sonra tekrar dene." });
        }

        var ids = results.Select(r => r.Id).ToList();
        var existing = await _context.Movies
            .Where(m => m.TmdbId != null && ids.Contains(m.TmdbId.Value))
            .ToDictionaryAsync(m => m.TmdbId!.Value, m => m.Id);

        return results
            .Where(r => !string.IsNullOrWhiteSpace(r.Title))
            .Select(r => new TmdbSearchResultDto(
                r.Id,
                r.Title!,
                r.ReleaseDate is { Length: >= 4 } && int.TryParse(r.ReleaseDate[..4], out var y) ? y : null,
                r.PosterPath is null ? null : $"https://image.tmdb.org/t/p/w92{r.PosterPath}",
                existing.TryGetValue(r.Id, out var movieId) ? movieId : null))
            .ToList();
    }

    // POST /api/admin/import/tmdb/27205 
    [HttpPost("tmdb/{tmdbId:int}")]
    public async Task<IActionResult> AddByTmdbId(int tmdbId)
    {
        try
        {
            var (result, movie) = await _import.AddByTmdbIdAsync(tmdbId);
            return result switch
            {
                TmdbAddResult.Added => Ok(new { id = movie!.Id, title = movie.Title }),
                TmdbAddResult.AlreadyExists => Conflict(new { error = "Bu film zaten var." }),
                TmdbAddResult.NotFound => NotFound(new { error = "Film TMDB'de bulunamadı." }),
                _ => UnprocessableEntity(new { error = "Filmin bilgileri eksik (afiş veya yıl yok), eklenemedi." }),
            };
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return StatusCode(503, new { error = "TMDB'ye ulaşılamadı, biraz sonra tekrar dene." });
        }
    }
}
