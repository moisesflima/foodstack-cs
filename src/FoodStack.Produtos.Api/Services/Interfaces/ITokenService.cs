namespace FoodStack.Produtos.Api.Services.Interfaces;

public interface ITokenService
{
    string GenerateToken(string username, string role);
    string? ExtractUsername(string token);
    bool ValidateToken(string token);
}
