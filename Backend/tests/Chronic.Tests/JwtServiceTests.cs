using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Chronic.Infrastructure.Services;
using Microsoft.Extensions.Configuration;

namespace Chronic.Tests;

public class JwtServiceTests
{
    private static JwtService CreateService(string? expiresInMinutes = "30")
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:SecretKey"] = "test-secret-key-that-is-long-enough-for-hmac-sha256",
            ["Jwt:Issuer"] = "chronic-tests",
            ["Jwt:Audience"] = "chronic-tests-client",
            ["Jwt:ExpiresInMinutes"] = expiresInMinutes,
        };
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new JwtService(config);
    }

    [Fact]
    public void GenerateToken_ContainsUserClaimsIssuerAndAudience()
    {
        var token = new JwtSecurityTokenHandler().ReadJwtToken(
            CreateService().GenerateToken("user-1", "ali@example.com", "User"));

        Assert.Equal("user-1", token.Subject);
        Assert.Equal("ali@example.com", token.Claims.Single(c => c.Type == JwtRegisteredClaimNames.Email).Value);
        Assert.Equal("User", token.Claims.Single(c => c.Type == ClaimTypes.Role).Value);
        Assert.Equal("chronic-tests", token.Issuer);
        Assert.Contains("chronic-tests-client", token.Audiences);
    }

    [Fact]
    public void GenerateToken_UsesConfiguredExpiry()
    {
        var before = DateTime.UtcNow;
        var token = new JwtSecurityTokenHandler().ReadJwtToken(
            CreateService("30").GenerateToken("user-1", "ali@example.com", "User"));

        Assert.InRange(token.ValidTo, before.AddMinutes(29), before.AddMinutes(31));
    }

    [Fact]
    public void GenerateToken_DefaultsToSixtyMinutesWhenExpiryMissing()
    {
        var before = DateTime.UtcNow;
        var token = new JwtSecurityTokenHandler().ReadJwtToken(
            CreateService(null).GenerateToken("user-1", "ali@example.com", "User"));

        Assert.InRange(token.ValidTo, before.AddMinutes(59), before.AddMinutes(61));
    }

    [Fact]
    public void GenerateToken_GivesEachTokenAUniqueId()
    {
        var service = CreateService();
        var handler = new JwtSecurityTokenHandler();

        var a = handler.ReadJwtToken(service.GenerateToken("u", "e@x.com", "User")).Id;
        var b = handler.ReadJwtToken(service.GenerateToken("u", "e@x.com", "User")).Id;

        Assert.NotEqual(a, b);
    }

    [Fact]
    public void GenerateRefreshToken_Returns64RandomBytes()
    {
        var service = CreateService();

        var first = service.GenerateRefreshToken();
        var second = service.GenerateRefreshToken();

        Assert.Equal(64, Convert.FromBase64String(first).Length);
        Assert.NotEqual(first, second);
    }
}
