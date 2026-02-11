using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using FoodStack.Produtos.Api.Services.Implementations;

namespace FoodStack.Produtos.Tests.UnitTests.Services;

public class TokenServiceTests
{
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<TokenService>> _mockLogger;
    private readonly TokenService _service;

    public TokenServiceTests()
    {
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<TokenService>>();

        // Setup configuration
        _mockConfiguration.Setup(c => c["Jwt:Secret"])
            .Returns("VGhpcyBpcyBhIDI1NiBiaXQgc2VjcmV0IGtleSBmb3IgSldUIEhNQUMtU0hBMjU2IHRoYXQgaXMgc2VjdXJlIGVub3VnaA==");
        _mockConfiguration.Setup(c => c["Jwt:Issuer"])
            .Returns("foodstack");
        _mockConfiguration.Setup(c => c["Jwt:Audience"])
            .Returns("foodstack-api");
        _mockConfiguration.Setup(c => c["Jwt:ExpirationMinutes"])
            .Returns("60");

        _service = new TokenService(_mockConfiguration.Object, _mockLogger.Object);
    }

    [Fact]
    public void GenerateToken_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var username = "testuser";
        var role = "USER";

        // Act
        var token = _service.GenerateToken(username, role);

        // Assert
        token.Should().NotBeNullOrEmpty();
        token.Split('.').Should().HaveCount(3); // JWT has 3 parts: header.payload.signature
    }

    [Fact]
    public void ExtractUsername_ValidToken_ReturnsUsername()
    {
        // Arrange
        var username = "testuser";
        var role = "USER";
        var token = _service.GenerateToken(username, role);

        // Act
        var extractedUsername = _service.ExtractUsername(token);

        // Assert
        extractedUsername.Should().Be(username);
    }

    [Fact]
    public void ValidateToken_ValidToken_ReturnsTrue()
    {
        // Arrange
        var username = "testuser";
        var role = "USER";
        var token = _service.GenerateToken(username, role);

        // Act
        var isValid = _service.ValidateToken(token);

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void ValidateToken_InvalidToken_ReturnsFalse()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var isValid = _service.ValidateToken(invalidToken);

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void ExtractUsername_InvalidToken_ReturnsNull()
    {
        // Arrange
        var invalidToken = "invalid.token.here";

        // Act
        var username = _service.ExtractUsername(invalidToken);

        // Assert
        username.Should().BeNull();
    }
}
