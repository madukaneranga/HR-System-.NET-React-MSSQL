using FluentAssertions;
using HRManagement.API.Models.Domain;
using HRManagement.API.Services;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace HRManagement.Tests.Services;

public class TokenServiceTests
{
    private readonly IConfiguration _config;

    public TokenServiceTests()
    {
        var inMemory = new Dictionary<string, string?>
        {
            ["JwtSettings:Key"]           = "TestSecretKey_AtLeast32CharsLong_ForHMACSHA256!!",
            ["JwtSettings:Issuer"]        = "TestIssuer",
            ["JwtSettings:Audience"]      = "TestAudience",
            ["JwtSettings:ExpiryMinutes"] = "480"
        };

        _config = new ConfigurationBuilder()
            .AddInMemoryCollection(inMemory)
            .Build();
    }

    [Fact]
    public void GenerateToken_ReturnsNonEmptyString()
    {
        // Arrange
        var service = new TokenService(_config);
        var user    = new User { UserId = 1, Username = "testuser", RoleName = "Admin", RoleId = 1 };

        // Act
        var token = service.GenerateToken(user);

        // Assert
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void GenerateToken_IsValidJwtFormat()
    {
        // Arrange
        var service = new TokenService(_config);
        var user    = new User { UserId = 1, Username = "testuser", RoleName = "HR", RoleId = 2 };

        // Act
        var token = service.GenerateToken(user);

        // Assert — JWT has 3 parts separated by dots
        token.Split('.').Should().HaveCount(3);
    }

    [Fact]
    public void GetExpiry_IsInFuture()
    {
        // Arrange
        var service = new TokenService(_config);

        // Act
        var expiry = service.GetExpiry();

        // Assert
        expiry.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void GetExpiry_IsApproximately8HoursFromNow()
    {
        // Arrange
        var service = new TokenService(_config);

        // Act
        var expiry = service.GetExpiry();
        var diff   = expiry - DateTime.UtcNow;

        // Assert — should be within 1 minute of 8 hours
        diff.TotalMinutes.Should().BeApproximately(480, 1);
    }

    [Fact]
    public void GenerateToken_ContainsRoleClaim()
    {
        // Arrange
        var service = new TokenService(_config);
        var user    = new User { UserId = 5, Username = "hruser", RoleName = "HR", RoleId = 2 };

        // Act
        var token   = service.GenerateToken(user);

        // Decode payload (middle part, base64url)
        var parts   = token.Split('.');
        var padding = (4 - parts[1].Length % 4) % 4;
        var payload = Convert.FromBase64String(parts[1] + new string('=', padding));
        var json    = System.Text.Encoding.UTF8.GetString(payload);

        // Assert
        json.Should().Contain("HR");
        json.Should().Contain("hruser");
    }
}
