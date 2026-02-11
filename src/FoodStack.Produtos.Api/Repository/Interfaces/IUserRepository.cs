using FoodStack.Produtos.Api.Models.Entities;

namespace FoodStack.Produtos.Api.Repository.Interfaces;

public interface IUserRepository
{
    Task<User?> FindByUsernameAsync(string username);
    Task<User> SaveAsync(User user);
}
