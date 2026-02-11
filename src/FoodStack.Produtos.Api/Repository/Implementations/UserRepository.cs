using Microsoft.EntityFrameworkCore;
using FoodStack.Produtos.Api.Data;
using FoodStack.Produtos.Api.Models.Entities;
using FoodStack.Produtos.Api.Repository.Interfaces;

namespace FoodStack.Produtos.Api.Repository.Implementations;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> FindByUsernameAsync(string username)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Username == username);
    }

    public async Task<User> SaveAsync(User user)
    {
        user.DataCriacao = DateTime.UtcNow;
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
}
