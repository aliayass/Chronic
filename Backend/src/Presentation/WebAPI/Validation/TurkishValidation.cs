using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace Chronic.WebAPI.Validation;

/// <summary>
/// Doğrulama hatalarını Türkçeleştirir (web + mobil istemciler <c>errors</c> içindeki ilk mesajı
/// doğrudan kullanıcıya gösterir):
/// <list type="bullet">
/// <item>DataAnnotations varsayılan (İngilizce) mesajları → Türkçe şablonlar; DTO'da özel
/// <c>ErrorMessage</c> verilmişse ona dokunulmaz.</item>
/// <item>Alan adları → Türkçe görünen ad (<c>Email</c> → "E-posta").</item>
/// <item>Model binding / bozuk JSON mesajları → Türkçe; iç tip adları istemciye sızmaz.</item>
/// <item><c>errors</c> anahtarları JSON gövdesiyle aynı biçimde camelCase (<c>email</c>, <c>items[0].title</c>).</item>
/// </list>
/// </summary>
public static class TurkishValidation
{
    /// <summary>Alan adı → kullanıcıya gösterilecek Türkçe ad. Listede yoksa alan adı olduğu gibi kullanılır.</summary>
    private static readonly Dictionary<string, string> DisplayNames = new(StringComparer.OrdinalIgnoreCase)
    {
        ["FirstName"] = "Ad",
        ["LastName"] = "Soyad",
        ["FullName"] = "Ad soyad",
        ["Email"] = "E-posta",
        ["Password"] = "Şifre",
        ["NewPassword"] = "Yeni şifre",
        ["CurrentPassword"] = "Mevcut şifre",
        ["Token"] = "Doğrulama kodu",
        ["RefreshToken"] = "Oturum anahtarı",
        ["Title"] = "Başlık",
        ["Content"] = "İçerik",
        ["Summary"] = "Özet",
        ["Tags"] = "Etiketler",
        ["Slug"] = "Bağlantı adı",
        ["CoverImageUrl"] = "Kapak görseli",
        ["Name"] = "Ad",
        ["Description"] = "Açıklama",
        ["Status"] = "Durum",
        ["Priority"] = "Öncelik",
        ["DueDate"] = "Son tarih",
        ["ProjectId"] = "Proje",
        ["Mood"] = "Ruh hali",
        ["Term"] = "Terim",
        ["Definition"] = "Tanım",
        ["Category"] = "Kategori",
        ["Code"] = "Kod",
        ["Language"] = "Dil",
        ["Message"] = "Mesaj",
        ["NoteText"] = "Not metni",
        ["History"] = "Sohbet geçmişi",
        ["Date"] = "Tarih",
    };

    public static void Configure(MvcOptions options)
    {
        options.ModelMetadataDetailsProviders.Add(new TurkishMetadataProvider());

        var m = options.ModelBindingMessageProvider;
        m.SetMissingBindRequiredValueAccessor(field => $"{field} alanı için değer verilmedi.");
        m.SetMissingKeyOrValueAccessor(() => "Değer zorunludur.");
        m.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz.");
        m.SetValueMustNotBeNullAccessor(field => $"{field} boş olamaz.");
        m.SetAttemptedValueIsInvalidAccessor((value, field) => $"'{value}' değeri {field} için geçersiz.");
        m.SetNonPropertyAttemptedValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
        m.SetUnknownValueIsInvalidAccessor(field => $"{field} için verilen değer geçersiz.");
        m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Verilen değer geçersiz.");
        m.SetValueIsInvalidAccessor(value => $"'{value}' değeri geçersiz.");
        m.SetValueMustBeANumberAccessor(field => $"{field} bir sayı olmalı.");
        m.SetNonPropertyValueMustBeANumberAccessor(() => "Değer bir sayı olmalı.");
    }

    /// <summary>
    /// <see cref="ApiBehaviorOptions.InvalidModelStateResponseFactory"/>: ModelState'i Türkçe ve
    /// camelCase anahtarlı <see cref="ValidationProblemDetails"/>'a çevirir.
    /// </summary>
    public static IActionResult InvalidModelStateResponse(ActionContext context)
    {
        var source = context.ModelState;
        // Bozuk JSON'da System.Text.Json "$" / "$.alan" anahtarlarıyla hata ekler; gövde null kaldığı için
        // ayrıca "dto alanı zorunludur" gibi yanıltıcı bir hata da oluşur. JSON hatası varsa yalnızca onlar döner.
        var jsonErrors = source.Where(e => e.Key.StartsWith('$') && e.Value!.Errors.Count > 0).ToList();
        var entries = jsonErrors.Count > 0
            ? jsonErrors
            : source.Where(e => e.Value!.Errors.Count > 0).ToList();

        var translated = new ModelStateDictionary();
        foreach (var (key, entry) in entries)
        {
            if (key.StartsWith('$'))
            {
                var field = key.TrimStart('$').TrimStart('.');
                translated.AddModelError(field.Length == 0 ? "body" : ToCamelCasePath(field),
                    field.Length == 0
                        ? "İstek gövdesi geçerli bir JSON değil."
                        : $"{DisplayNameFor(field)} alanının değeri geçersiz biçimde.");
                continue;
            }

            foreach (var error in entry!.Errors)
            {
                translated.AddModelError(ToCamelCasePath(key),
                    string.IsNullOrEmpty(error.ErrorMessage) ? "Geçersiz değer." : error.ErrorMessage);
            }
        }

        var factory = context.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problem = factory.CreateValidationProblemDetails(context.HttpContext, translated, StatusCodes.Status400BadRequest);
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    }

    private static string DisplayNameFor(string jsonPath)
    {
        var last = jsonPath.Split('.').Last();
        var bracket = last.IndexOf('[');
        if (bracket >= 0) last = last[..bracket];
        return DisplayNames.TryGetValue(last, out var name) ? name : last;
    }

    /// <summary><c>Items[0].DueDate</c> → <c>items[0].dueDate</c>.</summary>
    internal static string ToCamelCasePath(string key)
        => string.Join('.', key.Split('.').Select(part =>
            part.Length == 0 || char.IsLower(part[0]) ? part : char.ToLowerInvariant(part[0]) + part[1..]));

    private sealed class TurkishMetadataProvider : IDisplayMetadataProvider, IValidationMetadataProvider
    {
        public void CreateDisplayMetadata(DisplayMetadataProviderContext context)
        {
            var name = context.Key.Name;
            if (name is null || context.DisplayMetadata.DisplayName is not null) return;
            if (DisplayNames.TryGetValue(name, out var display))
                context.DisplayMetadata.DisplayName = () => display;
        }

        public void CreateValidationMetadata(ValidationMetadataProviderContext context)
        {
            // Hem açık [Required] vb. hem de nullable olmayan referans tipler için örtük eklenen [Required].
            foreach (var attribute in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
            {
                if (attribute.ErrorMessageResourceType is not null || !HasDefaultMessage(attribute))
                    continue;
                var template = TemplateFor(attribute);
                if (template is not null) attribute.ErrorMessage = template;
            }
        }

        /// <summary>
        /// DTO'da özel mesaj verilmemiş mi? Bazı öznitelikler (ör. <see cref="EmailAddressAttribute"/>)
        /// varsayılan İngilizce mesajı <c>ErrorMessage</c>'a kendisi yazar; yeni bir örnekle karşılaştırılır.
        /// </summary>
        private static bool HasDefaultMessage(ValidationAttribute attribute)
        {
            if (string.IsNullOrEmpty(attribute.ErrorMessage)) return true;
            var type = attribute.GetType();
            return type.GetConstructor(Type.EmptyTypes) is not null
                && Activator.CreateInstance(type) is ValidationAttribute fresh
                && fresh.ErrorMessage == attribute.ErrorMessage;
        }

        // {0} = alan adı, {1}/{2} = özniteliğin parametreleri (ASP.NET Core FormatErrorMessage sırası).
        private static string? TemplateFor(ValidationAttribute attribute) => attribute switch
        {
            RequiredAttribute => "{0} alanı zorunludur.",
            StringLengthAttribute { MinimumLength: > 0 } => "{0} en az {2}, en fazla {1} karakter olmalı.",
            StringLengthAttribute => "{0} en fazla {1} karakter olabilir.",
            MaxLengthAttribute => "{0} en fazla {1} karakter olabilir.",
            MinLengthAttribute => "{0} en az {1} karakter olmalı.",
            EmailAddressAttribute => "Geçerli bir e-posta adresi girin.",
            UrlAttribute => "{0} geçerli bir http(s) adresi olmalı.",
            RangeAttribute => "{0} {1} ile {2} arasında olmalı.",
            RegularExpressionAttribute => "{0} geçersiz biçimde.",
            CompareAttribute => "{0} ile {1} eşleşmiyor.",
            _ => null,
        };
    }
}
