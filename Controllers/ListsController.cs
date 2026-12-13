using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

 
namespace betterboxd_web.Controllers;


[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "ApiUser")]
public class ListsController : ControllerBase
{
    private readonly ListService _lists;

    public ListsController(ListService lists) => _lists = lists;

    private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    //GET
    [HttpGet]
    public async Task<List<ListSummaryDto>> GetMine() =>
        await _lists.GetMineAsync(UserId);

    // GET with-movie/5: bu filmin bulunduğu kendi listelerimin id'leri (mobilde "Listeye ekle" için)
    [HttpGet("with-movie/{movieId:int}")]
    public async Task<List<int>> GetListIdsWithMovie(int movieId) =>
        await _lists.GetListIdsWithMovieAsync(UserId, movieId);

    //GET id
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ListDetailDto>> GetById(int id)
    {
        var (result, list) = await _lists.GetByIdAsync(UserId, id);
        if (result != ListResult.Ok) return ToError(result);
        return list!;
    }

    //POST
    [HttpPost]
    public async Task<ActionResult<ListSummaryDto>> Create(ListSaveDto dto)
    {
        var list = await _lists.CreateAsync(UserId, dto);
        return CreatedAtAction(nameof(GetById), new { id = list.Id }, list);
    }

    //PUT id
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ListSaveDto dto)
    {
        var result = await _lists.UpdateAsync(UserId, id, dto);
        return result == ListResult.Ok ? NoContent() : ToError(result);
    }

    //DELETE id
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _lists.DeleteAsync(UserId, id);
        return result == ListResult.Ok ? NoContent() : ToError(result);
    }

    //POST list id
    [HttpPost("{id:int}/movies/{movieId:int}")]
    public async Task<IActionResult> AddMovie(int id, int movieId)
    {
        var result = await _lists.AddMovieAsync(UserId, id, movieId);
        return result == ListResult.Ok ? NoContent() : ToError(result);
    }

    //DELETE list id
    [HttpDelete("{id:int}/movies/{movieId:int}")]
    public async Task<IActionResult> RemoveMovie(int id, int movieId)
    {
        var result = await _lists.RemoveMovieAsync(UserId, id, movieId);
        return result == ListResult.Ok ? NoContent() : ToError(result);
    }
    private ObjectResult ToError(ListResult result) => result switch
    {
        ListResult.ListNotFound => NotFound(new { error = "Liste bulunamadı." }),
        ListResult.Forbidden => StatusCode(403, new { error = "Sadece kendi listenizi görebilir ve değiştirebilirsiniz." }),
        ListResult.MovieNotFound => NotFound(new { error = "Film bulunamadı." }),
        ListResult.MovieNotInList => NotFound(new { error = "Bu film listede değil." }),
        ListResult.AlreadyInList => Conflict(new { error = "Bu film zaten listede." }),
        _ => StatusCode(500, new { error = "Beklenmeyen bir hata oluştu." })
    };

}
