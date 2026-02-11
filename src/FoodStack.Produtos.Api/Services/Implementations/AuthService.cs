using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.DTOs.Responses;
using FoodStack.Produtos.Api.Repository.Interfaces;
using FoodStack.Produtos.Api.Services.Interfaces;

namespace FoodStack.Produtos.Api.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<AuthResponse> LoginAsync(AuthRequest request)
    {
        var user = await _userRepository.FindByUsernameAsync(request.Username);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            _logger.LogWarning("Failed login attempt for username: {Username}", request.Username);
            throw new UnauthorizedAccessException("Invalid credentials");
        }

        if (!user.Enabled || !user.AccountNonLocked || !user.AccountNonExpired || !user.CredentialsNonExpired)
        {
            _logger.LogWarning("Login attempt for disabled or locked account: {Username}", request.Username);
            throw new UnauthorizedAccessException("Account is disabled or locked");
        }

        var token = _tokenService.GenerateToken(user.Username, user.Role);

        _logger.LogInformation("User {Username} logged in successfully", request.Username);

        return new AuthResponse
        {
            Token = token
        };
    }
}
