using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc;

namespace betterboxd_web.Controllers;

[ApiController]
[Route("api/users/{userId}/photo")]
public class PhotosController : ControllerBase
{
    private readonly PhotoService _photos;

    public PhotosController(PhotoService photos) => _photos = photos;

    [HttpGet]
    public async Task<IActionResult> Get(string userId)
    {
        var photo = await _photos.GetAsync(userId);
        if (photo is null) return NotFound();

        Response.Headers["X-Content-Type-Options"] = "nosniff";
        Response.Headers.CacheControl = "public, max-age=86400";
        return File(photo.Data, photo.ContentType);
    }
}