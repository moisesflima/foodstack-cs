using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Caching.Distributed;
using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.Enums;
using FoodStack.Produtos.Api.Exceptions;
using FoodStack.Produtos.Api.Models.Entities;
using FoodStack.Produtos.Api.Repository.Interfaces;
using FoodStack.Produtos.Api.Services.Implementations;

namespace FoodStack.Produtos.Tests.UnitTests.Services;

public class ProdutoServiceTests
{
    private readonly Mock<IProdutoRepository> _mockRepository;
    private readonly Mock<IDistributedCache> _mockCache;
    private readonly Mock<ILogger<ProdutoService>> _mockLogger;
    private readonly ProdutoService _service;

    public ProdutoServiceTests()
    {
        _mockRepository = new Mock<IProdutoRepository>();
        _mockCache = new Mock<IDistributedCache>();
        _mockLogger = new Mock<ILogger<ProdutoService>>();
        _service = new ProdutoService(_mockRepository.Object, _mockCache.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingProduct_ReturnsProduct()
    {
        // Arrange
        var produtoId = 1L;
        var produto = Produto.Builder()
            .WithId(produtoId)
            .WithNome("Test Product")
            .WithPreco(10.50m)
            .WithRestauranteId(1)
            .Build();

        _mockCache.Setup(c => c.GetAsync(It.IsAny<string>(), default))
            .ReturnsAsync((byte[]?)null);
        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync(produto);

        // Act
        var result = await _service.GetByIdAsync(produtoId);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(produtoId);
        result.Nome.Should().Be("Test Product");
        result.Preco.Should().Be(10.50m);
    }

    [Fact]
    public async Task GetByIdAsync_NonExistingProduct_ThrowsNotFoundException()
    {
        // Arrange
        var produtoId = 999L;
        _mockCache.Setup(c => c.GetAsync(It.IsAny<string>(), default))
            .ReturnsAsync((byte[]?)null);
        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync((Produto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ProdutoNotFoundException>(() => _service.GetByIdAsync(produtoId));
    }

    [Fact]
    public async Task CreateAsync_ValidProduct_ReturnsCreatedProduct()
    {
        // Arrange
        var request = new ProdutoRequestDTO
        {
            Nome = "New Product",
            Descricao = "Test Description",
            Preco = 25.90m,
            Categoria = Categoria.LANCHES,
            RestauranteId = 1,
            Disponivel = true
        };

        var savedProduto = Produto.Builder()
            .WithId(1)
            .WithNome(request.Nome)
            .WithDescricao(request.Descricao)
            .WithPreco(request.Preco)
            .WithCategoria(request.Categoria.Value)
            .WithRestauranteId(request.RestauranteId)
            .WithDisponivel(request.Disponivel)
            .Build();

        _mockRepository.Setup(r => r.SaveAsync(It.IsAny<Produto>()))
            .ReturnsAsync(savedProduto);

        // Act
        var result = await _service.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Nome.Should().Be(request.Nome);
        result.Preco.Should().Be(request.Preco);
        _mockRepository.Verify(r => r.SaveAsync(It.IsAny<Produto>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_ExistingProduct_ReturnsUpdatedProduct()
    {
        // Arrange
        var produtoId = 1L;
        var existingProduto = Produto.Builder()
            .WithId(produtoId)
            .WithNome("Old Name")
            .WithPreco(10.00m)
            .WithRestauranteId(1)
            .Build();

        var request = new ProdutoRequestDTO
        {
            Nome = "Updated Name",
            Preco = 15.00m,
            RestauranteId = 1
        };

        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync(existingProduto);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Produto>()))
            .ReturnsAsync(existingProduto);

        // Act
        var result = await _service.UpdateAsync(produtoId, request);

        // Assert
        result.Should().NotBeNull();
        result.Nome.Should().Be(request.Nome);
        result.Preco.Should().Be(request.Preco);
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Produto>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_NonExistingProduct_ThrowsNotFoundException()
    {
        // Arrange
        var produtoId = 999L;
        var request = new ProdutoRequestDTO
        {
            Nome = "Updated Name",
            Preco = 15.00m,
            RestauranteId = 1
        };

        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync((Produto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ProdutoNotFoundException>(() => _service.UpdateAsync(produtoId, request));
    }

    [Fact]
    public async Task DeleteAsync_ExistingProduct_DeletesSuccessfully()
    {
        // Arrange
        var produtoId = 1L;
        var produto = Produto.Builder()
            .WithId(produtoId)
            .WithNome("Test Product")
            .WithPreco(10.00m)
            .WithRestauranteId(1)
            .Build();

        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync(produto);
        _mockRepository.Setup(r => r.DeleteAsync(produtoId))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteAsync(produtoId);

        // Assert
        _mockRepository.Verify(r => r.DeleteAsync(produtoId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NonExistingProduct_ThrowsNotFoundException()
    {
        // Arrange
        var produtoId = 999L;
        _mockRepository.Setup(r => r.FindByIdAsync(produtoId))
            .ReturnsAsync((Produto?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ProdutoNotFoundException>(() => _service.DeleteAsync(produtoId));
    }

    [Fact]
    public async Task GetByCategoriaAsync_ValidCategoria_ReturnsProducts()
    {
        // Arrange
        var categoria = Categoria.LANCHES;
        var produtos = new List<Produto>
        {
            Produto.Builder()
                .WithId(1)
                .WithNome("Product 1")
                .WithPreco(10.00m)
                .WithCategoria(categoria)
                .WithRestauranteId(1)
                .Build(),
            Produto.Builder()
                .WithId(2)
                .WithNome("Product 2")
                .WithPreco(15.00m)
                .WithCategoria(categoria)
                .WithRestauranteId(1)
                .Build()
        };

        _mockCache.Setup(c => c.GetAsync(It.IsAny<string>(), default))
            .ReturnsAsync((byte[]?)null);
        _mockRepository.Setup(r => r.FindByCategoriaAsync(categoria))
            .ReturnsAsync(produtos);

        // Act
        var result = await _service.GetByCategoriaAsync(categoria);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.All(p => p.Categoria == categoria).Should().BeTrue();
    }

    [Fact]
    public async Task GetByRestauranteIdAsync_ValidRestauranteId_ReturnsProducts()
    {
        // Arrange
        var restauranteId = 1L;
        var produtos = new List<Produto>
        {
            Produto.Builder()
                .WithId(1)
                .WithNome("Product 1")
                .WithPreco(10.00m)
                .WithRestauranteId(restauranteId)
                .Build()
        };

        _mockCache.Setup(c => c.GetAsync(It.IsAny<string>(), default))
            .ReturnsAsync((byte[]?)null);
        _mockRepository.Setup(r => r.FindByRestauranteIdAsync(restauranteId))
            .ReturnsAsync(produtos);

        // Act
        var result = await _service.GetByRestauranteIdAsync(restauranteId);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(1);
        result.All(p => p.RestauranteId == restauranteId).Should().BeTrue();
    }
}
