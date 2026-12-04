using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Chronic.Application.Common;

/// <summary>
/// Saklanan içerikten (TipTap JSON belgesi, HTML ya da düz metin) aranabilir / gösterilebilir düz metin.
/// </summary>
public static partial class PlainText
{
    public static string From(string? content)
    {
        if (string.IsNullOrWhiteSpace(content)) return string.Empty;

        var trimmed = content.TrimStart();
        if (trimmed.StartsWith('{'))
        {
            try
            {
                using var doc = JsonDocument.Parse(trimmed);
                if (doc.RootElement.ValueKind == JsonValueKind.Object
                    && doc.RootElement.TryGetProperty("type", out var type)
                    && type.ValueKind == JsonValueKind.String && type.GetString() == "doc")
                {
                    var sb = new StringBuilder();
                    CollectText(doc.RootElement, sb);
                    return Collapse(sb.ToString());
                }
            }
            catch (JsonException)
            {
                // JSON değil — HTML/düz metin olarak devam.
            }
        }

        return Collapse(System.Net.WebUtility.HtmlDecode(HtmlTag().Replace(content, " ")));
    }

    /// <summary>
    /// <paramref name="text"/> içinde <paramref name="query"/>'nin geçtiği yerin çevresinden en fazla
    /// <paramref name="maxLength"/> karakterlik parça; eşleşme yoksa baştan.
    /// </summary>
    public static string Snippet(string text, string query, int maxLength = 140)
    {
        if (text.Length <= maxLength) return text;

        var index = text.IndexOf(query, StringComparison.CurrentCultureIgnoreCase);
        if (index < 0) return text[..maxLength].TrimEnd() + "…";

        var start = Math.Max(0, index - maxLength / 3);
        var end = Math.Min(text.Length, start + maxLength);
        start = Math.Max(0, end - maxLength);
        return (start > 0 ? "…" : "") + text[start..end].Trim() + (end < text.Length ? "…" : "");
    }

    private static void CollectText(JsonElement node, StringBuilder sb)
    {
        if (node.ValueKind != JsonValueKind.Object) return;

        if (node.TryGetProperty("text", out var text) && text.ValueKind == JsonValueKind.String)
            sb.Append(text.GetString());

        if (node.TryGetProperty("content", out var children) && children.ValueKind == JsonValueKind.Array)
        {
            foreach (var child in children.EnumerateArray())
                CollectText(child, sb);
            sb.Append(' '); // blok sınırı
        }
    }

    private static string Collapse(string value) => Whitespace().Replace(value, " ").Trim();

    [GeneratedRegex("<[^>]+>")]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
