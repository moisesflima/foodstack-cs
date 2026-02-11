using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.DTOs.Responses;
using FoodStack.Produtos.Api.Enums;

namespace FoodStack.Produtos.Api.Services.Interfaces;

public interface IProdutoService
{
    Task<ProdutoResponseDTO> GetByIdAsync(long id);
    Task<PageResponse<ProdutoResponseDTO>> GetAllAsync(int page, int size, string sort);
    Task<List<ProdutoResponseDTO>> GetByCategoriaAsync(Categoria categoria);
    Task<List<ProdutoResponseDTO>> GetByRestauranteIdAsync(long restauranteId);
    Task<ProdutoResponseDTO> CreateAsync(ProdutoRequestDTO request);
    Task<ProdutoResponseDTO> UpdateAsync(long id, ProdutoRequestDTO request);
    Task DeleteAsync(long id);
}
