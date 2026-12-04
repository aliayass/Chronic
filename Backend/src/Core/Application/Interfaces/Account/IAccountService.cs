using Chronic.Application.DTOs.Account;

namespace Chronic.Application.Interfaces.Account;

/// <summary>
/// Hesap yönetimi: profil, veri dışa aktarma ve hesabın kalıcı silinmesi.
/// Şifre değiştirme oturum ürettiği için <c>IAuthService</c>'tedir.
/// </summary>
public interface IAccountService
{
    Task<AccountProfileDto> GetProfileAsync(string userId, CancellationToken ct = default);
    Task<AccountProfileDto> UpdateProfileAsync(string userId, string firstName, string lastName, CancellationToken ct = default);
    Task<AccountExportDto> ExportAsync(string userId, CancellationToken ct = default);

    /// <summary>
    /// Şifre doğruysa kullanıcıyı ve sahip olduğu tüm satırları (silinmiş olarak işaretlenenler dahil)
    /// kalıcı olarak siler. Şifre yanlışsa <see cref="InvalidOperationException"/> fırlatır.
    /// </summary>
    Task DeleteAsync(string userId, string password, CancellationToken ct = default);
}
