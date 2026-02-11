using System.ComponentModel.DataAnnotations;
using FoodStack.Produtos.Api.Enums;

namespace FoodStack.Produtos.Api.DTOs.Requests;

public class ProdutoRequestDTO
{
    [Required(ErrorMessage = "Nome is required")]
    [MaxLength(255, ErrorMessage = "Nome cannot exceed 255 characters")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Descricao cannot exceed 1000 characters")]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Preco is required")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Preco must be greater than 0")]
    public decimal Preco { get; set; }

    public Categoria? Categoria { get; set; }

    [Required(ErrorMessage = "RestauranteId is required")]
    [Range(1, long.MaxValue, ErrorMessage = "RestauranteId must be a positive number")]
    public long RestauranteId { get; set; }

    [MaxLength(500, ErrorMessage = "ImagemUrl cannot exceed 500 characters")]
    public string? ImagemUrl { get; set; }

    public bool Disponivel { get; set; } = true;

    [Range(0, int.MaxValue, ErrorMessage = "TempoPreparoMinutos must be a positive number")]
    public int? TempoPreparoMinutos { get; set; }
}
