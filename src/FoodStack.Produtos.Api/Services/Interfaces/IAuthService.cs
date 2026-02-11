using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.DTOs.Responses;

namespace FoodStack.Produtos.Api.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(AuthRequest request);
}
