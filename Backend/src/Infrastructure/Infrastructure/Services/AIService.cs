using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Chronic.Application.Common;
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
        _model = configuration["AI:OpenAI:Model"] ?? "gpt-4o-mini";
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
        var systemPrompt = NoteChatSystemPrompt
            .Replace("{TITLE}", string.IsNullOrWhiteSpace(title) ? "(başlıksız)" : title)
            .Replace("{TEXT}", string.IsNullOrWhiteSpace(noteText) ? "(içerik henüz yazılmamış)" : noteText);

        var messages = new List<object> { new { role = "system", content = systemPrompt } };
        messages.AddRange(history.Select(t => (object)new { role = t.Role, content = t.Content }));
        messages.Add(new { role = "user", content = message });

        return await SendChatCompletionAsync(_apiKey, _chatModel, messages, ct);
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

    private Task<string> CallOpenAIAsync(string apiKey, string model, string systemPrompt, string userPrompt, CancellationToken ct)
        => SendChatCompletionAsync(apiKey, model, new List<object>
        {
            new { role = "system", content = systemPrompt },
            new { role = "user", content = userPrompt }
        }, ct);

    /// <summary>
    /// OpenAI chat completions çağrısı. Hata durumunda <see cref="AIServiceException"/> fırlatır
    /// (API bunu 502/503 ProblemDetails yapar); sağlayıcının ham hata gövdesi yalnızca loglanır.
    /// İstemci isteği iptal ederse <see cref="OperationCanceledException"/> olduğu gibi yükselir.
    /// </summary>
    private async Task<string> SendChatCompletionAsync(string apiKey, string model, List<object> messages, CancellationToken ct)
    {
        if (string.IsNullOrEmpty(apiKey))
            throw AIServiceException.NotConfigured();

        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.openai.com/v1/chat/completions");
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = JsonContent.Create(new { model, temperature = 0.7, messages });

            using var response = await _httpClient.SendAsync(request, ct);
            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("OpenAI hatası {Status} (model {Model}): {Body}", (int)response.StatusCode, model, body);
                throw AIServiceException.Unavailable();
            }

            var json = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            var content = json.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            if (string.IsNullOrWhiteSpace(content))
                throw AIServiceException.Unavailable();
            return content;
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex) when (ex is not AIServiceException)
        {
            // Ağ hatası, zaman aşımı, beklenmeyen yanıt biçimi.
            _logger.LogError(ex, "OpenAI isteği başarısız (model {Model})", model);
            throw AIServiceException.Unavailable(ex);
        }
    }
}
