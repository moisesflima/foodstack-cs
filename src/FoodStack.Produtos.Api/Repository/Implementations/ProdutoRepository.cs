using Microsoft.EntityFrameworkCore;
using FoodStack.Produtos.Api.Data;
using FoodStack.Produtos.Api.Enums;
using FoodStack.Produtos.Api.Models.Entities;
using FoodStack.Produtos.Api.Repository.Interfaces;

namespace FoodStack.Produtos.Api.Repository.Implementations;

public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _context;

    public ProdutoRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Produto?> FindByIdAsync(long id)
    {
        return await _context.Produtos.FindAsync(id);
    }

    public async Task<List<Produto>> FindAllAsync(int page, int size, string sort)
    {
        var query = _context.Produtos.AsQueryable();

        // Apply sorting
        query = ApplySorting(query, sort);

        // Apply pagination
        return await query
            .Skip(page * size)
            .Take(size)
            .ToListAsync();
    }

    public async Task<long> CountAsync()
    {
        return await _context.Produtos.LongCountAsync();
    }

    public async Task<List<Produto>> FindByCategoriaAsync(Categoria categoria)
    {
        return await _context.Produtos
            .Where(p => p.Categoria == categoria)
            .ToListAsync();
    }

    public async Task<List<Produto>> FindByRestauranteIdAsync(long restauranteId)
    {
        return await _context.Produtos
            .Where(p => p.RestauranteId == restauranteId)
            .ToListAsync();
    }

    public async Task<Produto> SaveAsync(Produto produto)
    {
        produto.DataCriacao = DateTime.UtcNow;
        produto.DataAtualizacao = DateTime.UtcNow;
        
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task<Produto> UpdateAsync(Produto produto)
    {
        produto.DataAtualizacao = DateTime.UtcNow;
        
        _context.Produtos.Update(produto);
        await _context.SaveChangesAsync();
        return produto;
    }

    public async Task DeleteAsync(long id)
    {
        var produto = await FindByIdAsync(id);
        if (produto != null)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }
    }

    private IQueryable<Produto> ApplySorting(IQueryable<Produto> query, string sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return query.OrderBy(p => p.Id);
        }

        var sortParams = sort.Split(',');
        var sortField = sortParams[0].Trim().ToLower();
        var sortDirection = sortParams.Length > 1 ? sortParams[1].Trim().ToLower() : "asc";

        query = sortField switch
        {
            "nome" => sortDirection == "desc" ? query.OrderByDescending(p => p.Nome) : query.OrderBy(p => p.Nome),
            "preco" => sortDirection == "desc" ? query.OrderByDescending(p => p.Preco) : query.OrderBy(p => p.Preco),
            "categoria" => sortDirection == "desc" ? query.OrderByDescending(p => p.Categoria) : query.OrderBy(p => p.Categoria),
            "datacriacao" => sortDirection == "desc" ? query.OrderByDescending(p => p.DataCriacao) : query.OrderBy(p => p.DataCriacao),
            _ => sortDirection == "desc" ? query.OrderByDescending(p => p.Id) : query.OrderBy(p => p.Id)
        };

        return query;
    }
}
