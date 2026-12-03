using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Chronic.Application.Common;

public static partial class SlugHelper
{
    public const int MaxLength = 80;

    private static readonly Dictionary<char, string> TurkishMap = new()
    {
        ['ç'] = "c", ['Ç'] = "c",
        ['ğ'] = "g", ['Ğ'] = "g",
        ['ı'] = "i", ['I'] = "i", ['İ'] = "i",
        ['ö'] = "o", ['Ö'] = "o",
        ['ş'] = "s", ['Ş'] = "s",
        ['ü'] = "u", ['Ü'] = "u",
    };

    /// <summary>"Merhaba Dünya! C# İpuçları" → "merhaba-dunya-c-ipuclari"</summary>
    public static string Generate(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;

        var sb = new StringBuilder(text.Length);
        foreach (var ch in text.Trim())
        {
            if (TurkishMap.TryGetValue(ch, out var mapped)) sb.Append(mapped);
            else sb.Append(ch);
        }

        // Kalan aksanları sök (é → e)
        var normalized = sb.ToString().Normalize(NormalizationForm.FormD);
        var ascii = new StringBuilder(normalized.Length);
        foreach (var ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                ascii.Append(ch);
        }

        var slug = ascii.ToString().ToLowerInvariant();
        slug = NonAlphaNumeric().Replace(slug, "-");
        slug = MultiDash().Replace(slug, "-").Trim('-');

        if (slug.Length > MaxLength)
            slug = slug[..MaxLength].TrimEnd('-');

        return slug;
    }

    [GeneratedRegex("[^a-z0-9]+")]
    private static partial Regex NonAlphaNumeric();

    [GeneratedRegex("-{2,}")]
    private static partial Regex MultiDash();
}
