using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using betterboxd_web.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace betterboxd_web.Pages.Admin.Movies
{
    public class EditModel : PageModel
    {
        private readonly BetterboxdContext _context;

        public EditModel(BetterboxdContext context) => _context = context;

        [BindProperty(SupportsGet =true)]
        public int Id { get; set; }

        [BindProperty]
        public MovieInput Input { get; set; } = new();

        public List<SelectListItem> Turler { get; set; } = new();

        public bool PuanKilitli { get; set; }
        public int? TmdbId { get; set; }

        [TempData]
        public string? Message { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var film = await _context.Movies.FindAsync(Id);
            if (film is null) return NotFound();

            Input = new MovieInput
            {
                Title = film.Title,
                Director = film.Director,
                Year = film.Year,
                GenreId = film.GenreId,
                Rating = film.Rating,
                PosterUrl = film.PosterUrl,
                Description = film.Description
            };
            TmdbId = film.TmdbId;

            await YukleAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var film = await _context.Movies.FindAsync(Id);
            if (film is null) return NotFound();

            if (!await _context.Genres.AnyAsync(g => g.Id == Input.GenreId))
                ModelState.AddModelError("Input.GenreId", "Bir tür seç.");

            await YukleAsync();

            if (!ModelState.IsValid)
            {
                TmdbId = film.TmdbId;
                return Page();
            }

            film.Title = Input.Title.Trim();
            film.Director = Input.Director.Trim();
            film.Year = Input.Year;
            film.GenreId = Input.GenreId;
            film.PosterUrl = string.IsNullOrWhiteSpace(Input.PosterUrl) ? null : Input.PosterUrl.Trim();
            film.Description = string.IsNullOrWhiteSpace(Input.Description) ? null : Input.Description.Trim();
            if (!PuanKilitli)
                film.Rating = film.BaseRating = Math.Round(Input.Rating, 1);

            await _context.SaveChangesAsync();

            Message = $"\"{film.Title}\" güncellendi.";
            return RedirectToPage("Index");

        }

        private async Task YukleAsync()
        {
            PuanKilitli = await _context.Reviews.AnyAsync(r => r.MovieId == Id);
            Turler = await _context.Genres
                .OrderBy(g => g.Ad)
                .Select(g => new SelectListItem(g.Ad, g.Id.ToString()))
                .ToListAsync();
        }
    }
}
