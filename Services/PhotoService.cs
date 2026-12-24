using betterboxd_web.Data;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

public class PhotoService
{
    public const int MaxBytes = 5 * 1024 * 1024;

    private readonly BetterboxdContext _context;

    public PhotoService(BetterboxdContext context) => _context = context;


    public async Task<string?> GetUrlAsync(string userId)
    {
        var updatedAt = await _context.UserPhotos
            .Where(p => p.UserId == userId)
            .Select(p => (DateTime?)p.UpdatedAt)
            .FirstOrDefaultAsync();

        return updatedAt is null ? null : $"/api/users/{userId}/photo?v={updatedAt.Value.Ticks}";
    }

    public Task<UserPhoto?> GetAsync(string userId) =>
        _context.UserPhotos.AsNoTracking().FirstOrDefaultAsync(p => p.UserId == userId);

    public async Task<string?> SaveAsync(string userId, IFormFile? file)
    {
        if (file is null || file.Length == 0) return "Bir fotoğraf seç.";
        if (file.Length > MaxBytes) return "Fotoğraf en fazla 5 MB olabilir.";

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        var data = stream.ToArray();

        var contentType = DetectType(data);
        if (contentType is null) return "Yalnızca JPG, PNG veya WebP fotoğraf yüklenebilir.";

        var photo = await _context.UserPhotos.FirstOrDefaultAsync(p => p.UserId == userId);
        if (photo is null)
        {
            photo = new UserPhoto { UserId = userId };
            _context.UserPhotos.Add(photo);
        }

        photo.Data = data;
        photo.ContentType = contentType;
        photo.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return null;
    }

    public async Task DeleteAsync(string userId)
    {
        var photo = await _context.UserPhotos.FirstOrDefaultAsync(p => p.UserId == userId);
        if (photo is null) return;

        _context.UserPhotos.Remove(photo);
        await _context.SaveChangesAsync();
    }
    private static string? DetectType(byte[] d)
    {
        if (d.Length > 3 && d[0] == 0xFF && d[1] == 0xD8 && d[2] == 0xFF)
            return "image/jpeg";
        if (d.Length > 8 && d[0] == 0x89 && d[1] == 0x50 && d[2] == 0x4E && d[3] == 0x47)
            return "image/png";
        if (d.Length > 12 && d[0] == 'R' && d[1] == 'I' && d[2] == 'F' && d[3] == 'F'
            && d[8] == 'W' && d[9] == 'E' && d[10] == 'B' && d[11] == 'P')
            return "image/webp";
        return null;
    }
}