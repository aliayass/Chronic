namespace Chronic.IntegrationTests;

/// <summary>
/// Sahiplik testleri için paylaşılan ortam: tek fabrika + iki kullanıcı (A ve B).
/// Yalnızca 2 auth isteği harcar, böylece "auth" rate limit'ine takılmaz.
/// </summary>
public class OwnershipFixture : IAsyncLifetime
{
    public ChronicApiFactory Factory { get; } = new();
    public HttpClient Anonymous { get; private set; } = null!;
    public HttpClient UserA { get; private set; } = null!;
    public HttpClient UserB { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        Anonymous = Factory.CreateClient();
        var tokenA = await TestHelpers.RegisterAsync(Anonymous, TestHelpers.UniqueEmail("owner-a"));
        var tokenB = await TestHelpers.RegisterAsync(Anonymous, TestHelpers.UniqueEmail("intruder-b"));
        UserA = TestHelpers.CreateAuthorizedClient(Factory, tokenA);
        UserB = TestHelpers.CreateAuthorizedClient(Factory, tokenB);
    }

    public Task DisposeAsync()
    {
        Anonymous.Dispose();
        UserA.Dispose();
        UserB.Dispose();
        Factory.Dispose();
        return Task.CompletedTask;
    }
}
