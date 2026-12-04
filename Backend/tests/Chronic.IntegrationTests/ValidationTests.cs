using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Chronic.IntegrationTests;

/// <summary>
/// Doğrulama sözleşmesi: <c>errors</c> anahtarları camelCase, mesajlar Türkçe (istemciler ilk mesajı
/// doğrudan gösterir); bozuk JSON'da iç tip adları sızmaz. AI sağlayıcısı yoksa 503 ProblemDetails.
/// </summary>
public class ValidationTests
{
    private static async Task<JsonElement> ReadValidationErrorsAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        var raw = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("Chronic.", raw);          // iç tip adları sızmaz
        Assert.DoesNotContain("The ", raw);              // İngilizce varsayılan mesaj kalmadı
        var body = JsonSerializer.Deserialize<JsonElement>(raw, TestHelpers.Json);
        Assert.Equal("Doğrulama hatası", body.GetProperty("title").GetString());
        return body.GetProperty("errors");
    }

    private static string FirstError(JsonElement errors, string key)
        => errors.GetProperty(key)[0].GetString()!;

    [Fact]
    public async Task Register_MissingFields_ReturnsTurkishRequiredMessages_WithCamelCaseKeys()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register", new { });

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal("Ad alanı zorunludur.", FirstError(errors, "firstName"));
        Assert.Equal("Soyad alanı zorunludur.", FirstError(errors, "lastName"));
        Assert.Equal("E-posta alanı zorunludur.", FirstError(errors, "email"));
        Assert.Equal("Şifre alanı zorunludur.", FirstError(errors, "password"));
    }

    [Fact]
    public async Task Register_InvalidValues_ReturnsTurkishFormatAndLengthMessages()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/register",
            new { firstName = new string('a', 101), lastName = "B", email = "not-an-email", password = "short" });

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal("Ad en fazla 100 karakter olabilir.", FirstError(errors, "firstName"));
        Assert.Equal("Geçerli bir e-posta adresi girin.", FirstError(errors, "email"));
        Assert.Equal("Şifre en az 8, en fazla 128 karakter olmalı.", FirstError(errors, "password"));
    }

    [Fact]
    public async Task ImplicitRequired_NonNullableProperty_IsTurkish()
    {
        using var factory = new ChronicApiFactory();
        using var anonymous = factory.CreateClient();
        var token = await TestHelpers.RegisterAsync(anonymous, TestHelpers.UniqueEmail("val"));
        using var client = TestHelpers.CreateAuthorizedClient(factory, token);

        // AISuggestTagsRequestDto(string Content): öznitelik yok, nullable olmadığı için örtük [Required].
        var response = await client.PostAsJsonAsync("/api/ai/suggest-tags", new { });

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal("İçerik alanı zorunludur.", FirstError(errors, "content"));
    }

    [Fact]
    public async Task WrongJsonType_ReturnsFieldError_WithoutMisleadingBodyRequired()
    {
        using var factory = new ChronicApiFactory();
        using var anonymous = factory.CreateClient();
        var token = await TestHelpers.RegisterAsync(anonymous, TestHelpers.UniqueEmail("val"));
        using var client = TestHelpers.CreateAuthorizedClient(factory, token);

        var response = await client.PostAsync("/api/dictionary",
            new StringContent("""{"term": 42, "definition": "x"}""", Encoding.UTF8, "application/json"));

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal("Terim alanının değeri geçersiz biçimde.", FirstError(errors, "term"));
        Assert.Single(errors.EnumerateObject());
    }

    [Fact]
    public async Task MalformedJson_ReturnsBodyError()
    {
        using var factory = new ChronicApiFactory();
        using var client = factory.CreateClient();

        var response = await client.PostAsync("/api/auth/login",
            new StringContent("bu bir JSON değil", Encoding.UTF8, "application/json"));

        var errors = await ReadValidationErrorsAsync(response);
        Assert.Equal("İstek gövdesi geçerli bir JSON değil.", FirstError(errors, "body"));
    }

    [Fact]
    public async Task AI_WithoutApiKey_Returns503Problem_AndDailyRecapStillWorks()
    {
        using var factory = new ChronicApiFactory();   // fabrika AI anahtarını boş verir
        using var anonymous = factory.CreateClient();
        var token = await TestHelpers.RegisterAsync(anonymous, TestHelpers.UniqueEmail("ai"));
        using var client = TestHelpers.CreateAuthorizedClient(factory, token);

        foreach (var (path, payload) in new (string, object)[]
        {
            ("/api/ai/suggest-tags", new { content = "PostgreSQL index" }),
            ("/api/ai/chat", new { message = "merhaba" }),
        })
        {
            var response = await client.PostAsJsonAsync(path, payload);
            Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            var body = await response.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
            Assert.Equal("Servis kullanılamıyor", body.GetProperty("title").GetString());
            Assert.Equal("AI özelliği sunucuda yapılandırılmamış.", body.GetProperty("detail").GetString());
        }

        // Günün özeti AI olmadan da sayıları döner (AI'ya gitmesi için o gün bir içerik olmalı); özet alanında kullanıcıya uygun mesaj olur.
        var note = await client.PostAsJsonAsync("/api/notes", new { title = "Bugün", content = "index", parentId = (Guid?)null });
        Assert.Equal(HttpStatusCode.Created, note.StatusCode);
        var recap = await client.GetAsync($"/api/ai/daily-recap?date={DateTime.UtcNow:yyyy-MM-dd}");
        Assert.Equal(HttpStatusCode.OK, recap.StatusCode);
        var recapBody = await recap.Content.ReadFromJsonAsync<JsonElement>(TestHelpers.Json);
        Assert.Contains("yapılandırılmamış", recapBody.GetProperty("summary").GetString());
    }
}
