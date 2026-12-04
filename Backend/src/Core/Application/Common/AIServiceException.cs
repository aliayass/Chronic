namespace Chronic.Application.Common;

/// <summary>
/// AI sağlayıcısına ulaşılamadı ya da sağlayıcı hata döndü. API bunu ProblemDetails olarak
/// <c>502 Bad Gateway</c> (yapılandırma eksikse <c>503 Service Unavailable</c>) şeklinde döner;
/// mesaj kullanıcıya gösterilebilir, sağlayıcının ham hata gövdesini içermez.
/// </summary>
public class AIServiceException : Exception
{
    /// <summary>Sunucuda API anahtarı yok — geçici değil, yönetici müdahalesi gerekir.</summary>
    public bool IsNotConfigured { get; }

    public AIServiceException(string message, bool isNotConfigured = false, Exception? inner = null)
        : base(message, inner)
    {
        IsNotConfigured = isNotConfigured;
    }

    public static AIServiceException NotConfigured()
        => new("AI özelliği sunucuda yapılandırılmamış.", isNotConfigured: true);

    public static AIServiceException Unavailable(Exception? inner = null)
        => new("AI servisine şu an ulaşılamıyor. Lütfen biraz sonra tekrar deneyin.", inner: inner);
}
