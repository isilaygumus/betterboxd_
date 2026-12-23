using betterboxd_web.Data;
using betterboxd_web.Helpers;
using betterboxd_web.Models;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Services;

// Yorum kuralı (web ve API ortak kullanır): bir kullanıcı bir filme istediği kadar yorum yazabilir
// ama tek puanı vardır. Puan değişince kullanıcının o filmdeki bütün yorumlarında değişir.
public class ReviewService
{
    private readonly BetterboxdContext _context;

    public ReviewService(BetterboxdContext context) => _context = context;

    // Yorum ekler. Yorum boşsa yalnızca puanı kaydeder ya da günceller.
    public async Task<Review> AddAsync(string userId, int movieId, decimal rating, string? comment)
    {
        comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

        var mine = await _context.Reviews
            .Where(r => r.UserId == userId && r.MovieId == movieId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync();

        foreach (var r in mine) r.Rating = rating;

        // Sadece puan verilmiş (yorumsuz) kayıt varsa yeni yorum onun içine yazılır
        var review = comment is null
            ? mine.FirstOrDefault()
            : mine.FirstOrDefault(r => string.IsNullOrWhiteSpace(r.Comment));

        if (review is null)
        {
            review = new Review { UserId = userId, MovieId = movieId, Rating = rating, Comment = comment };
            _context.Reviews.Add(review);
        }
        else if (comment is not null)
        {
            review.Comment = comment;
            review.CreatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync();
        await RatingHelper.UpdateMovieRatingAsync(_context, movieId);
        return review;
    }

    // Tek bir yorumun metnini değiştirir; puan kullanıcının o filmdeki bütün yorumlarına uygulanır
    public async Task UpdateAsync(Review review, decimal rating, string? comment)
    {
        var mine = await _context.Reviews
            .Where(r => r.UserId == review.UserId && r.MovieId == review.MovieId)
            .ToListAsync();

        foreach (var r in mine) r.Rating = rating;
        review.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();

        await _context.SaveChangesAsync();
        await RatingHelper.UpdateMovieRatingAsync(_context, review.MovieId);
    }
}