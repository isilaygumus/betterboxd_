using System.ComponentModel.DataAnnotations;
using betterboxd_web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace betterboxd_web.Pages
{
    // Profil düzenleme: hesap bilgileri (kullanıcı adı, e-posta) ve şifre değiştirme
    public class ProfilDuzenleModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly AccountService _account;
        private readonly PhotoService _photos;

        public ProfilDuzenleModel(UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager, AccountService account, PhotoService photos)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _account = account;
            _photos = photos;
        }

        public string? PhotoUrl { get; set; }
        public string Initial { get; set; } = "?";

        [BindProperty]
        public HesapInput Hesap { get; set; } = new();

        [BindProperty]
        public SifreInput Sifre { get; set; } = new();

        // Profil sayfasının üstünde gösterilir
        [TempData]
        public string? HesapMessage { get; set; }

        public class HesapInput
        {
            [Required(ErrorMessage = "Kullanıcı adı zorunludur.")]
            [StringLength(50, MinimumLength = 3, ErrorMessage = "Kullanıcı adı 3-50 karakter olmalı.")]
            [Display(Name = "Kullanıcı adı")]
            public string UserName { get; set; } = string.Empty;

            [Required(ErrorMessage = "E-posta zorunludur.")]
            [EmailAddress(ErrorMessage = "Geçerli bir e-posta girin.")]
            [Display(Name = "E-posta")]
            public string Email { get; set; } = string.Empty;
        }

        public class SifreInput
        {
            [Required(ErrorMessage = "Mevcut şifreni gir.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mevcut şifre")]
            public string Current { get; set; } = string.Empty;

            [Required(ErrorMessage = "Yeni şifreyi gir.")]
            [DataType(DataType.Password)]
            [Display(Name = "Yeni şifre")]
            public string New { get; set; } = string.Empty;

            [Required(ErrorMessage = "Yeni şifreyi tekrar gir.")]
            [DataType(DataType.Password)]
            [Compare(nameof(New), ErrorMessage = "Yeni şifreler aynı değil.")]
            [Display(Name = "Yeni şifre (tekrar)")]
            public string Confirm { get; set; } = string.Empty;
        }

        // İki form aynı sayfada: yalnızca gönderilen formun kuralları denetlenir.
        // (Gönderilmeyen formun alanları önek olmadan bağlandığı için ModelState'i temizleyip yeniden doğruluyoruz.)
        private bool SadeceDogrula(object form, string prefix)
        {
            ModelState.Clear();
            return TryValidateModel(form, prefix);
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");

            await LoadPhotoAsync(user);
            Hesap = new HesapInput { UserName = user.UserName ?? "", Email = user.Email ?? "" };
            return Page();
        }

        private async Task LoadPhotoAsync(IdentityUser user)
        {
            PhotoUrl = await _photos.GetUrlAsync(user.Id);
            Initial = string.IsNullOrEmpty(user.UserName) ? "?" : user.UserName[..1].ToUpper();
        }

        public async Task<IActionResult> OnPostFotoAsync(IFormFile? foto)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");

            var error = await _photos.SaveAsync(user.Id, foto);
            if (error is not null)
            {
                ModelState.Clear();
                ModelState.AddModelError("Foto", error);
                await LoadPhotoAsync(user);
                Hesap = new HesapInput { UserName = user.UserName ?? "", Email = user.Email ?? "" };
                return Page();
            }

            HesapMessage = "Profil fotoğrafın güncellendi.";
            return RedirectToPage("/Profil");
        }

        public async Task<IActionResult> OnPostFotoSilAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");

            await _photos.DeleteAsync(user.Id);
            HesapMessage = "Profil fotoğrafın kaldırıldı.";
            return RedirectToPage("/Profil");
        }

        public async Task<IActionResult> OnPostHesapAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");
            await LoadPhotoAsync(user);

            if (!SadeceDogrula(Hesap, nameof(Hesap))) return Page();

            var result = await _account.UpdateAccountAsync(user, Hesap.UserName, Hesap.Email);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors)
                    ModelState.AddModelError("Hesap", e.Description);
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user); // menüdeki ad hemen değişsin
            HesapMessage = "Hesap bilgilerin güncellendi.";
            return RedirectToPage("/Profil");
        }

        public async Task<IActionResult> OnPostSifreAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null) return RedirectToPage("/Account/Login");

            await LoadPhotoAsync(user);
            Hesap = new HesapInput { UserName = user.UserName ?? "", Email = user.Email ?? "" };
            if (!SadeceDogrula(Sifre, nameof(Sifre))) return Page();

            var result = await _account.ChangePasswordAsync(user, Sifre.Current, Sifre.New);
            if (!result.Succeeded)
            {   
                foreach (var e in result.Errors)
                    ModelState.AddModelError("Sifre", e.Description);
                return Page();
            }

            await _signInManager.RefreshSignInAsync(user);
            HesapMessage = "Şifren değiştirildi.";
            return RedirectToPage("/Profil");
        }
    }
}
