using Microsoft.AspNetCore.Identity;

namespace betterboxd_web.Helpers;

// Identity'nin İngilizce hata mesajlarının Türkçesi (kayıt, profil düzenleme, şifre değiştirme)
public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError Hata(string code, string message) => new() { Code = code, Description = message };

    public override IdentityError DefaultError() =>
        Hata(nameof(DefaultError), "Bir hata oluştu, lütfen tekrar deneyin.");

    public override IdentityError DuplicateUserName(string userName) =>
        Hata(nameof(DuplicateUserName), $"\"{userName}\" kullanıcı adı başka biri tarafından kullanılıyor.");

    public override IdentityError DuplicateEmail(string email) =>
        Hata(nameof(DuplicateEmail), $"\"{email}\" e-posta adresiyle zaten bir hesap var.");

    public override IdentityError InvalidUserName(string? userName) =>
        Hata(nameof(InvalidUserName), "Kullanıcı adı yalnızca harf, rakam ve - . _ @ + karakterlerini içerebilir.");

    public override IdentityError InvalidEmail(string? email) =>
        Hata(nameof(InvalidEmail), "Geçerli bir e-posta adresi girin.");

    public override IdentityError PasswordMismatch() =>
        Hata(nameof(PasswordMismatch), "Mevcut şifre yanlış.");

    public override IdentityError PasswordTooShort(int length) =>
        Hata(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalı.");

    public override IdentityError PasswordRequiresDigit() =>
        Hata(nameof(PasswordRequiresDigit), "Şifrede en az bir rakam olmalı.");

    public override IdentityError PasswordRequiresLower() =>
        Hata(nameof(PasswordRequiresLower), "Şifrede en az bir küçük harf olmalı.");

    public override IdentityError PasswordRequiresUpper() =>
        Hata(nameof(PasswordRequiresUpper), "Şifrede en az bir büyük harf olmalı.");

    public override IdentityError PasswordRequiresNonAlphanumeric() =>
        Hata(nameof(PasswordRequiresNonAlphanumeric), "Şifrede en az bir özel karakter (ör. ! . *) olmalı.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
        Hata(nameof(PasswordRequiresUniqueChars), $"Şifrede en az {uniqueChars} farklı karakter olmalı.");
}
