using Microsoft.AspNetCore.Identity;

namespace Chronic.Persistence.Identity;

/// <summary>ASP.NET Identity hata mesajlarının Türkçesi (kayıt, şifre değiştirme/sıfırlama yanıtlarında görünür).</summary>
public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
{
    public override IdentityError DefaultError() => Error(nameof(DefaultError), "Bilinmeyen bir hata oluştu.");
    public override IdentityError ConcurrencyFailure() => Error(nameof(ConcurrencyFailure), "Kayıt başka bir işlem tarafından değiştirildi. Lütfen tekrar deneyin.");
    public override IdentityError PasswordMismatch() => Error(nameof(PasswordMismatch), "Mevcut şifre hatalı.");
    public override IdentityError InvalidToken() => Error(nameof(InvalidToken), "Bağlantının süresi dolmuş ya da geçersiz.");
    public override IdentityError InvalidUserName(string? userName) => Error(nameof(InvalidUserName), "Geçersiz kullanıcı adı.");
    public override IdentityError InvalidEmail(string? email) => Error(nameof(InvalidEmail), "Geçersiz e-posta adresi.");
    public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), "Bu e-posta adresi zaten kullanılıyor.");
    public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), "Bu e-posta adresi zaten kullanılıyor.");
    public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Şifre en az {length} karakter olmalı.");
    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => Error(nameof(PasswordRequiresUniqueChars), $"Şifre en az {uniqueChars} farklı karakter içermeli.");
    public override IdentityError PasswordRequiresNonAlphanumeric() => Error(nameof(PasswordRequiresNonAlphanumeric), "Şifre en az bir sembol içermeli.");
    public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Şifre en az bir rakam içermeli.");
    public override IdentityError PasswordRequiresLower() => Error(nameof(PasswordRequiresLower), "Şifre en az bir küçük harf içermeli.");
    public override IdentityError PasswordRequiresUpper() => Error(nameof(PasswordRequiresUpper), "Şifre en az bir büyük harf içermeli.");
    public override IdentityError UserLockoutNotEnabled() => Error(nameof(UserLockoutNotEnabled), "Hesap kilitleme etkin değil.");

    private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };
}
