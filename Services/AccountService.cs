using Microsoft.AspNetCore.Identity;

namespace betterboxd_web.Services;

// Profil düzenleme: kullanıcı adı, e-posta ve şifre değiştirme (web sayfası ve API ortak kullanır)
public class AccountService
{
    private readonly UserManager<IdentityUser> _userManager;

    public AccountService(UserManager<IdentityUser> userManager) => _userManager = userManager;

    // Yalnızca değişen alanlar kaydedilir. Hata olursa hiçbir alan değişmez.
    public async Task<IdentityResult> UpdateAccountAsync(IdentityUser user, string userName, string email)
    {
        userName = userName.Trim();
        email = email.Trim();
        var oldUserName = user.UserName;
        var oldEmail = user.Email;

        if (!string.Equals(user.UserName, userName, StringComparison.Ordinal))
            user.UserName = userName;
        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            user.Email = email;
            user.EmailConfirmed = true; // site e-posta doğrulaması kullanmıyor
        }

        // UpdateAsync kullanıcı adı ve e-postayı birlikte doğrular (benzersizlik, geçerli karakterler)
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            user.UserName = oldUserName;
            user.Email = oldEmail;
        }
        return result;
    }

    public Task<IdentityResult> ChangePasswordAsync(IdentityUser user, string current, string next) =>
        _userManager.ChangePasswordAsync(user, current, next);
}
