using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.DTOs.Responses;
using FoodStack.Produtos.Api.Enums;
using FoodStack.Produtos.Api.Exceptions;
using FoodStack.Produtos.Api.Models.Entities;
using FoodStack.Produtos.Api.Repository.Interfaces;
using FoodStack.Produtos.Api.Services.Interfaces;

namespace FoodStack.Produtos.Api.Services.Implementations;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;
    private readonly IDistributedCache _cache;
    private readonly ILogger<ProdutoService> _logger;
    private const int CacheDurationMinutes = 10;

    public ProdutoService(
        IProdutoRepository repository,
        IDistributedCache cache,
        ILogger<ProdutoService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<ProdutoResponseDTO> GetByIdAsync(long id)
    {
        var cacheKey = $"produto:id:{id}";
        var cachedProduct = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedProduct))
        {
            _logger.LogInformation("Product {Id} retrieved from cache", id);
            return JsonSerializer.Deserialize<ProdutoResponseDTO>(cachedProduct)!;
        }

        var produto = await _repository.FindByIdAsync(id);
        if (produto == null)
        {
            throw new ProdutoNotFoundException(id);
        }

        var response = MapToResponse(produto);

        // Cache the result
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheDurationMinutes)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(response), cacheOptions);

        return response;
    }

    public async Task<PageResponse<ProdutoResponseDTO>> GetAllAsync(int page, int size, string sort)
    {
        var cacheKey = $"produtos:page:{page}:size:{size}:sort:{sort}";
        var cachedPage = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedPage))
        {
            _logger.LogInformation("Product page retrieved from cache");
            return JsonSerializer.Deserialize<PageResponse<ProdutoResponseDTO>>(cachedPage)!;
        }

        var produtos = await _repository.FindAllAsync(page, size, sort);
        var totalElements = await _repository.CountAsync();
        var totalPages = (int)Math.Ceiling(totalElements / (double)size);

        var response = new PageResponse<ProdutoResponseDTO>
        {
            Content = produtos.Select(MapToResponse).ToList(),
            TotalElements = totalElements,
            TotalPages = totalPages,
            CurrentPage = page,
            PageSize = size,
            HasNext = page < totalPages - 1,
            HasPrevious = page > 0
        };

        // Cache the result
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheDurationMinutes)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(response), cacheOptions);

        return response;
    }

    public async Task<List<ProdutoResponseDTO>> GetByCategoriaAsync(Categoria categoria)
    {
        var cacheKey = $"produtos:categoria:{categoria}";
        var cachedProducts = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedProducts))
        {
            _logger.LogInformation("Products by category {Categoria} retrieved from cache", categoria);
            return JsonSerializer.Deserialize<List<ProdutoResponseDTO>>(cachedProducts)!;
        }

        var produtos = await _repository.FindByCategoriaAsync(categoria);
        var response = produtos.Select(MapToResponse).ToList();

        // Cache the result
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheDurationMinutes)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(response), cacheOptions);

        return response;
    }

    public async Task<List<ProdutoResponseDTO>> GetByRestauranteIdAsync(long restauranteId)
    {
        var cacheKey = $"produtos:restaurante:{restauranteId}";
        var cachedProducts = await _cache.GetStringAsync(cacheKey);

        if (!string.IsNullOrEmpty(cachedProducts))
        {
            _logger.LogInformation("Products by restaurant {RestauranteId} retrieved from cache", restauranteId);
            return JsonSerializer.Deserialize<List<ProdutoResponseDTO>>(cachedProducts)!;
        }

        var produtos = await _repository.FindByRestauranteIdAsync(restauranteId);
        var response = produtos.Select(MapToResponse).ToList();

        // Cache the result
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(CacheDurationMinutes)
        };
        await _cache.SetStringAsync(cacheKey, JsonSerializer.Serialize(response), cacheOptions);

        return response;
    }

    public async Task<ProdutoResponseDTO> CreateAsync(ProdutoRequestDTO request)
    {
        var produto = Produto.Builder()
            .WithNome(request.Nome)
            .WithPreco(request.Preco)
            .WithCategoria(request.Categoria ?? Categoria.LANCHES)
            .WithRestauranteId(request.RestauranteId)
            .WithDisponivel(request.Disponivel)
            .Build();

        if (!string.IsNullOrEmpty(request.Descricao))
            produto.Descricao = request.Descricao;

        if (!string.IsNullOrEmpty(request.ImagemUrl))
            produto.ImagemUrl = request.ImagemUrl;

        if (request.TempoPreparoMinutos.HasValue)
            produto.TempoPreparoMinutos = request.TempoPreparoMinutos.Value;

        var savedProduto = await _repository.SaveAsync(produto);

        // Invalidate relevant caches
        await InvalidateCachesAsync();

        return MapToResponse(savedProduto);
    }

    public async Task<ProdutoResponseDTO> UpdateAsync(long id, ProdutoRequestDTO request)
    {
        var existingProduto = await _repository.FindByIdAsync(id);
        if (existingProduto == null)
        {
            throw new ProdutoNotFoundException(id);
        }

        existingProduto.Nome = request.Nome;
        existingProduto.Descricao = request.Descricao;
        existingProduto.Preco = request.Preco;
        existingProduto.Categoria = request.Categoria;
        existingProduto.RestauranteId = request.RestauranteId;
        existingProduto.ImagemUrl = request.ImagemUrl;
        existingProduto.Disponivel = request.Disponivel;
        existingProduto.TempoPreparoMinutos = request.TempoPreparoMinutos;

        var updatedProduto = await _repository.UpdateAsync(existingProduto);

        // Invalidate caches
        await InvalidateCachesAsync();
        await _cache.RemoveAsync($"produto:id:{id}");

        return MapToResponse(updatedProduto);
    }

    public async Task DeleteAsync(long id)
    {
        var produto = await _repository.FindByIdAsync(id);
        if (produto == null)
        {
            throw new ProdutoNotFoundException(id);
        }

        await _repository.DeleteAsync(id);

        // Invalidate caches
        await InvalidateCachesAsync();
        await _cache.RemoveAsync($"produto:id:{id}");
    }

    private static ProdutoResponseDTO MapToResponse(Produto produto)
    {
        return new ProdutoResponseDTO
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            Categoria = produto.Categoria,
            RestauranteId = produto.RestauranteId,
            ImagemUrl = produto.ImagemUrl,
            Disponivel = produto.Disponivel,
            TempoPreparoMinutos = produto.TempoPreparoMinutos,
            DataCriacao = produto.DataCriacao,
            DataAtualizacao = produto.DataAtualizacao
        };
    }

    private async Task InvalidateCachesAsync()
    {
        // In a real-world scenario, you'd want to implement a more sophisticated cache invalidation strategy
        // For now, we'll just log that caches should be invalidated
        _logger.LogInformation("Cache invalidation triggered");
        
        // Note: Redis doesn't support wildcard deletion in IDistributedCache
        // In production, consider using a cache tagging strategy or direct Redis commands
        await Task.CompletedTask;
    }
}
