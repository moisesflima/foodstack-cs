using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FoodStack.Produtos.Api.Enums;

namespace FoodStack.Produtos.Api.Models.Entities;

public class Produto
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public long Id { get; set; }

    [Required]
    [MaxLength(255)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Descricao { get; set; }

    [Required]
    [Column(TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }

    [MaxLength(50)]
    public Categoria? Categoria { get; set; }

    [Required]
    public long RestauranteId { get; set; }

    [MaxLength(500)]
    public string? ImagemUrl { get; set; }

    public bool Disponivel { get; set; } = true;

    public int? TempoPreparoMinutos { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateTime DataAtualizacao { get; set; } = DateTime.UtcNow;

    // Builder Pattern
    public static ProdutoBuilder Builder() => new ProdutoBuilder();

    public class ProdutoBuilder
    {
        private readonly Produto _produto = new Produto();

        public ProdutoBuilder WithId(long id)
        {
            _produto.Id = id;
            return this;
        }

        public ProdutoBuilder WithNome(string nome)
        {
            _produto.Nome = nome;
            return this;
        }

        public ProdutoBuilder WithDescricao(string descricao)
        {
            _produto.Descricao = descricao;
            return this;
        }

        public ProdutoBuilder WithPreco(decimal preco)
        {
            _produto.Preco = preco;
            return this;
        }

        public ProdutoBuilder WithCategoria(Categoria categoria)
        {
            _produto.Categoria = categoria;
            return this;
        }

        public ProdutoBuilder WithRestauranteId(long restauranteId)
        {
            _produto.RestauranteId = restauranteId;
            return this;
        }

        public ProdutoBuilder WithImagemUrl(string imagemUrl)
        {
            _produto.ImagemUrl = imagemUrl;
            return this;
        }

        public ProdutoBuilder WithDisponivel(bool disponivel)
        {
            _produto.Disponivel = disponivel;
            return this;
        }

        public ProdutoBuilder WithTempoPreparoMinutos(int tempoPreparoMinutos)
        {
            _produto.TempoPreparoMinutos = tempoPreparoMinutos;
            return this;
        }

        public Produto Build()
        {
            return _produto;
        }
    }
}
