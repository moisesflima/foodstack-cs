using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.Models.Entities;
using FoodStack.Produtos.Api.Repository.Interfaces;
using FoodStack.Produtos.Api.Services.Implementations;
using FoodStack.Produtos.Api.Services.Interfaces;

namespace FoodStack.Produtos.Tests.UnitTests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepository;
    private readonly Mock<ITokenService> _mockTokenService;
    private readonly Mock<ILogger<AuthService>> _mockLogger;
    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockTokenService = new Mock<ITokenService>();
        _mockLogger = new Mock<ILogger<AuthService>>();
        _service = new AuthService(_mockUserRepository.Object, _mockTokenService.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "admin",
            Password = "admin"
        };

        var user = new User
        {
            Id = 1,
            Username = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = "ADMIN",
            Enabled = true,
            AccountNonExpired = true,
            AccountNonLocked = true,
            CredentialsNonExpired = true
        };

        var expectedToken = "fake.jwt.token";

        _mockUserRepository.Setup(r => r.FindByUsernameAsync(request.Username))
            .ReturnsAsync(user);
        _mockTokenService.Setup(t => t.GenerateToken(user.Username, user.Role))
            .Returns(expectedToken);

        // Act
        var result = await _service.LoginAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "admin",
            Password = "wrongpassword"
        };

        var user = new User
        {
            Id = 1,
            Username = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = "ADMIN",
            Enabled = true
        };

        _mockUserRepository.Setup(r => r.FindByUsernameAsync(request.Username))
            .ReturnsAsync(user);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.LoginAsync(request));
    }

    [Fact]
    public async Task LoginAsync_NonExistingUser_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "nonexistent",
            Password = "password"
        };

        _mockUserRepository.Setup(r => r.FindByUsernameAsync(request.Username))
            .ReturnsAsync((User?)null);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.LoginAsync(request));
    }

    [Fact]
    public async Task LoginAsync_DisabledAccount_ThrowsUnauthorizedException()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "admin",
            Password = "admin"
        };

        var user = new User
        {
            Id = 1,
            Username = "admin",
            Password = BCrypt.Net.BCrypt.HashPassword("admin"),
            Role = "ADMIN",
            Enabled = false, // Account is disabled
            AccountNonExpired = true,
            AccountNonLocked = true,
            CredentialsNonExpired = true
        };

        _mockUserRepository.Setup(r => r.FindByUsernameAsync(request.Username))
            .ReturnsAsync(user);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _service.LoginAsync(request));
    }
}
