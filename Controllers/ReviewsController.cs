using System.Linq.Expressions;
using System.Security.Claims;
using betterboxd_web.Data;
using betterboxd_web.Dtos;
using betterboxd_web.Helpers;
using betterboxd_web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using betterboxd_web.Services;

namespace betterboxd_web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly BetterboxdContext _context;
        private readonly ReviewService _reviews;

        public ReviewsController(BetterboxdContext context, ReviewService reviews)
        {
            _context = context;
            _reviews = reviews;
        }

        private static readonly Expression<Func<Review, ReviewDtos>> ToDto = r => new ReviewDtos
        {
            Id = r.Id,
            MovieId = r.MovieId,
            MovieTitle = r.Movie.Title,
            UserId = r.UserId,
            UserName = r.User.UserName!,
            Rating = r.Rating,
            Comment = r.Comment,
            CreatedAt = r.CreatedAt
        };

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        //GET
        [HttpGet]
        public async Task<List<ReviewDtos>> GetAll([FromQuery] int? movieId) =>
            await _context.Reviews
                .Where(r => movieId == null || r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedAt)
                .Select(ToDto).ToListAsync();

        //GET id
        [HttpGet("{id}")]
        public async Task<ActionResult<ReviewDtos>> GetById(int id)
        {
            var review = await _context.Reviews.Where(r => r.Id ==
            id).Select(ToDto).FirstOrDefaultAsync();
            return review is null ? NotFound() : review;
        }

        //POST: yeni yorum ekler; yorum boşsa yalnızca puanı kaydeder ya da günceller 
        [Authorize(Policy = "ApiUser")]
        [HttpPost]
        public async Task<IActionResult> Create(ReviewCreateDto dto)
        {
            if (dto.Rating * 2 % 1 != 0)
                return BadRequest(new { error = "Puan yarım adımlarla verilmeli." });
            if (!await _context.Movies.AnyAsync(m => m.Id == dto.MovieId))
                return BadRequest(new { error = "Film bulunamadı." });

            var review = await _reviews.AddAsync(UserId, dto.MovieId, dto.Rating, dto.Comment);

            return CreatedAtAction(nameof(GetById), new { id = review.Id }, null);
        }

        //PUT 
        [Authorize(Policy = "ApiUser")]
        [HttpPut("{id}")]

        public async Task<IActionResult> Update(int id, ReviewUpdateDto dto)
        {
            if (dto.Rating * 2 % 1 != 0)
                return BadRequest(new { error = "Puan yarım adımlarla verilmeli." });

            var review = await _context.Reviews.FindAsync(id);
            if (review is null) return NotFound();
            if (review.UserId != UserId) return OnlyOwner();

            await _reviews.UpdateAsync(review, dto.Rating, dto.Comment);
            return NoContent();

        }

        //DELETE
        [Authorize(Policy = "ApiUser")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.Reviews.FirstOrDefaultAsync(r => r.Id == id);
            if (review is null) return NotFound();
            if (review.UserId != UserId && !User.IsInRole("Admin")) return OnlyOwner();

            _context.Reviews.Remove(review);
            await _context.SaveChangesAsync();
            await RatingHelper.UpdateMovieRatingAsync(_context, review.MovieId);
            return NoContent();
        }

        private ObjectResult OnlyOwner() =>
      StatusCode(403, new { error = "Sadece kendi yorumunuzu değiştirebilirsiniz." });
    }
}
