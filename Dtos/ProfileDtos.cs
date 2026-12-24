namespace betterboxd_web.Dtos;

// Mobil profil ekranı için tek istekte gelen özet (web Profil sayfasıyla aynı veriler)
public class ProfileDto
{
    public string UserName { get; set; } = "";
    public string? Email { get; set; }
    public string? PhotoUrl { get; set; }
    public int WatchedCount { get; set; }
    public int CommentCount { get; set; }
    public int ListCount { get; set; }
    public List<ProfileMovieDto> Favorites { get; set; } = new();
    public List<ProfileWatchedDto> RecentWatched { get; set; } = new();
    public List<ProfileReviewDto> RecentReviews { get; set; } = new();
}

public class ProfileMovieDto
{
    public int MovieId { get; set; }
    public string Title { get; set; } = "";
    public int Year { get; set; }
    public string? PosterUrl { get; set; }
}

public class ProfileWatchedDto : ProfileMovieDto
{
    // Puan verilmeden "izlendi" denmiş olabilir
    public decimal? Rating { get; set; }
    public DateTime WatchedAt { get; set; }
}

public class ProfileReviewDto : ProfileMovieDto
{
    public decimal Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; }
}

// PUT api/profile
public class ProfileUpdateDto
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
    [System.ComponentModel.DataAnnotations.StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalı.")]
    public string UserName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "E-posta zorunludur.")]
    [System.ComponentModel.DataAnnotations.EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
    public string Email { get; set; } = "";
}

// POST api/profile/password
public class PasswordChangeDto
{
    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Mevcut şifreni gir.")]
    public string CurrentPassword { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Yeni şifreyi gir.")]
    [System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 6, ErrorMessage = "Yeni şifre 6-100 karakter olmalı.")]
    public string NewPassword { get; set; } = "";
}
