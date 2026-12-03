using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Chronic.Application.DTOs.AI;
using Chronic.Application.Interfaces.AI;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Chronic.Infrastructure.Services;

public class AIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _model;
    private readonly string _chatModel;
    private readonly string _journalApiKey;
    private readonly string _journalModel;
    private readonly ILogger<AIService> _logger;

    public AIService(HttpClient httpClient, IConfiguration configuration, ILogger<AIService> logger)
    {
        _httpClient = httpClient;
        _apiKey = configuration["AI:OpenAI:ApiKey"] ?? "";
        _model = configuration["AI:OpenAI:Model"] ?? "gpt-3.5-turbo";
        _chatModel = configuration["AI:OpenAI:ChatModel"] ?? "gpt-4o-mini";
        // Günlük için ayrı anahtar opsiyonel; verilmezse genel OpenAI anahtarı kullanılır.
        var journalKey = configuration["AI:Journal:ApiKey"];
        _journalApiKey = string.IsNullOrWhiteSpace(journalKey) ? _apiKey : journalKey;
        _journalModel = configuration["AI:Journal:Model"] ?? "gpt-4o";
        _logger = logger;
    }

    public async Task<string> SummarizeNoteAsync(string content, CancellationToken ct = default)
        => await CallOpenAIAsync(_apiKey, _model, "Sen profesyonel bir mühendis asistanısın.",
            "Aşağıdaki teknik notu bir mühendis için özetle ve önemli noktaları maddeler halinde çıkar:\n\n" + content, ct);

    public async Task<string> ExplainCodeAsync(string code, string language, CancellationToken ct = default)
        => await CallOpenAIAsync(_apiKey, _model, "Sen profesyonel bir mühendis asistanısın.",
            $"Aşağıdaki {language} kodunu detaylıca açıkla, ne işe yaradığını ve mantığını anlat:\n\n{code}", ct);

    public async Task<string> SuggestTagsAsync(string content, CancellationToken ct = default)
        => await CallOpenAIAsync(_apiKey, _model, "Sen profesyonel bir mühendis asistanısın.",
            "Aşağıdaki içerik için en uygun 5 teknik etiketi (virgülle ayrılmış şekilde) öner:\n\n" + content, ct);

    public async Task<string> ExtractJournalTagsAsync(string title, string content, CancellationToken ct = default)
    {
        var prompt = $"""
            Aşağıdaki günlük metninden önemli teknik terimleri, kavramları ve anahtar kelimeleri çıkar.
            Sadece virgülle ayrılmış etiketler döndür, başka hiçbir şey yazma.
            Maksimum 8 etiket. Türkçe veya İngilizce olabilir, orijinal dildeki terim ne ise onu kullan.

            Başlık: {title}
            İçerik: {content}
            """;
        return await CallOpenAIAsync(_journalApiKey, _journalModel,
            "Sen bir teknik içerik analizcisisin. Yalnızca istenen formatta yanıt ver.",
            prompt, ct);
    }

    public async Task<string> EvaluateJournalAsync(string title, string content, string mood, CancellationToken ct = default)
    {
        var systemPrompt = """
            Sen empatik ve anlayışlı bir kişisel koç ve mühendis mentörüsün.
            Kullanıcının günlük yazısını okuyarak içten, yapıcı ve motive edici bir değerlendirme yaparsın.
            Değerlendirmende şunlara değin:
            1. Günün genel tonu ve ruh hali hakkında empatik bir yorum
            2. Öne çıkan başarılar veya öğrenmeler
            3. Gelişim için somut bir öneri veya bakış açısı
            4. Motivasyonu artıracak kısa bir kapanış cümlesi
            Türkçe yaz. Samimi ve kişisel ol, kalıp cümlelerden kaçın.
            """;

        var userPrompt = $"Başlık: {title}\nRuh hali: {mood}\n\nGünlük:\n{content}";
        return await CallOpenAIAsync(_journalApiKey, _journalModel, systemPrompt, userPrompt, ct);
    }

    public async Task<string> ChatWithNoteAsync(string title, string noteText, IReadOnlyList<AIChatTurnDto> history, string message, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_apiKey))
            throw new InvalidOperationException("AI API anahtarı sunucuda yapılandırılmamış (AI__OpenAI__ApiKey).");

        var systemPrompt = NoteChatSystemPrompt
            .Replace("{TITLE}", string.IsNullOrWhiteSpace(title) ? "(başlıksız)" : title)
            .Replace("{TEXT}", string.IsNullOrWhiteSpace(noteText) ? "(içerik henüz yazılmamış)" : noteText);

        var messages = new List<object> { new { role = "system", content = systemPrompt } };
        messages.AddRange(history.Select(t => (object)new { role = t.Role, content = t.Content }));
        messages.Add(new { role = "user", content = message });

        var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = JsonContent.Create(new { model = _chatModel, temperature = 0.7, messages });

        var response = await _httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            _logger.LogError("OpenAI sohbet hatası {Status}: {Body}", (int)response.StatusCode, body);
            // Sağlayıcının ham hata gövdesi istemciye gönderilmez.
            throw new HttpRequestException($"AI servisi yanıt veremedi ({(int)response.StatusCode}).");
        }

        var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
        return json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString() ?? "";
    }

    private const string NoteChatSystemPrompt = """
Sen yardımcı, Türkçe konuşan bir not asistanısın. Kullanıcının üzerinde çalıştığı notu bağlam olarak alıyorsun. Cevaplarını bu nota göre ver, gerektiğinde Markdown kullan, kısa ve net ol.

ÖNEMLİ — Yanıt formatı kuralları:
1. Kullanıcı NOT İÇERİĞİNİ değiştirmeni isterse (örn: yeniden yaz, iyileştir, özetle, vs.), yanıtının İLK SATIRINA "[ÖNERI:DEĞİŞTİR]" etiketini koy, sonraki satırlarda SADECE yeni içeriği Markdown olarak ver. Başka açıklama EKLEME.
2. Kullanıcı NOTA YENİ BİR PARAGRAF/BÖLÜM EKLEMENİ isterse, yanıtının ilk satırına "[ÖNERI:EKLE]" etiketini koy, sonra eklenecek içeriği Markdown olarak ver.
3. Yanıtı ASLA ``` üçlü backtick ile sarma; doğrudan ham Markdown yaz.
4. Soru-cevap, açıklama, sohbet ise etiket KULLANMA — normal cevap ver.

═══ NOT BAŞLIĞI ═══
{TITLE}

═══ NOT İÇERİĞİ ═══
{TEXT}
""";

    private async Task<string> CallOpenAIAsync(string apiKey, string model, string systemPrompt, string userPrompt, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(apiKey))
            return "AI API anahtarı yapılandırılmamış.";

        try
        {
            var requestBody = new
            {
                model,
                messages = new[]
                {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = userPrompt }
                },
                temperature = 0.7
            };

            var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = JsonContent.Create(requestBody);

            var response = await _httpClient.SendAsync(request, ct);
            response.EnsureSuccessStatusCode();

            var jsonResponse = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            return jsonResponse.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString()
                   ?? "AI cevap üretemedi.";
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "OpenAI API hatası");
            return "AI servisiyle iletişim kurulurken hata oluştu.";
        }
    }
}
