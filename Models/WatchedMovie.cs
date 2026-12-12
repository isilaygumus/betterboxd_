using Microsoft.AspNetCore.Identity;

namespace betterboxd_web.Models;

// Kullanıcının "İzlendi" olarak işaretlediği filmler. Puan ve yorum isteğe bağlı olduğu için
// yorumdan (Review) ayrı tutulur; yorum yazılan film de izlenmiş sayılır.
public class WatchedMovie
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;
    public IdentityUser User { get; set; } = null!;

    public int MovieId { get; set; }
    public Movie Movie { get; set; } = null!;

    public DateTime WatchedAt { get; set; } = DateTime.UtcNow;
}
