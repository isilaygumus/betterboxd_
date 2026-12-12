using System.Security.Claims;
using betterboxd_web.Dtos;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages.Lists;

public class CreateModel : PageModel
{
    private readonly ListService _lists;

    public CreateModel(ListService lists) => _lists = lists;

    // Ad zorunlu ve en fazla 100 karakter: kurallar ListSaveDto'da
    [BindProperty]
    public ListSaveDto Input { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    private string? CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    public IActionResult OnGet()
    {
        if (CurrentUserId is null) return RedirectToPage("/Account/Login");
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var userId = CurrentUserId;
        if (userId is null) return RedirectToPage("/Account/Login");

        // Sadece boşluktan oluşan ad da geçersiz
        if (string.IsNullOrWhiteSpace(Input.Name))
            ModelState.AddModelError("Input.Name", "Liste adı zorunlu.");

        if (!ModelState.IsValid) return Page();

        var list = await _lists.CreateAsync(userId, Input);

        Message = "Liste oluşturuldu. Film detay sayfalarından bu listeye film ekleyebilirsin.";
        return RedirectToPage("/Lists/Details", new { id = list.Id });
    }
}
