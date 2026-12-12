using Microsoft.AspNetCore.Identity;

namespace betterboxd_web.Models;

// Kullanıcının favori filmleri (profilin en üstünde, en fazla 4 tane)
public class FavoriteMovie
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;
    public IdentityUser User { get; set; } = null!;

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    public DateTime AddedAt { get; set; } = DateTime.UtcNow;
}
