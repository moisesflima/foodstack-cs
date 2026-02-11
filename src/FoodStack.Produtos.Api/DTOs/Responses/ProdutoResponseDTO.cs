using FoodStack.Produtos.Api.Enums;

namespace FoodStack.Produtos.Api.DTOs.Responses;

public class ProdutoResponseDTO
{
    public long Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public Categoria? Categoria { get; set; }
    public long RestauranteId { get; set; }
    public string? ImagemUrl { get; set; }
    public bool Disponivel { get; set; }
    public int? TempoPreparoMinutos { get; set; }
    public DateTime DataCriacao { get; set; }
    public DateTime DataAtualizacao { get; set; }
}
