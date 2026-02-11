using FoodStack.Produtos.Api.Enums;
using FoodStack.Produtos.Api.Models.Entities;

namespace FoodStack.Produtos.Api.Repository.Interfaces;

public interface IProdutoRepository
{
    Task<Produto?> FindByIdAsync(long id);
    Task<List<Produto>> FindAllAsync(int page, int size, string sort);
    Task<long> CountAsync();
    Task<List<Produto>> FindByCategoriaAsync(Categoria categoria);
    Task<List<Produto>> FindByRestauranteIdAsync(long restauranteId);
    Task<Produto> SaveAsync(Produto produto);
    Task<Produto> UpdateAsync(Produto produto);
    Task DeleteAsync(long id);
}
