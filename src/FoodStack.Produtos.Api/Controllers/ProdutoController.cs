using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FoodStack.Produtos.Api.DTOs.Requests;
using FoodStack.Produtos.Api.DTOs.Responses;
using FoodStack.Produtos.Api.Enums;
using FoodStack.Produtos.Api.Exceptions;
using FoodStack.Produtos.Api.Services.Interfaces;

namespace FoodStack.Produtos.Api.Controllers;

[ApiController]
[Route("api/produtos")]
[Authorize]
public class ProdutoController : ControllerBase
{
    private readonly IProdutoService _service;
    private readonly ILogger<ProdutoController> _logger;

    public ProdutoController(IProdutoService service, ILogger<ProdutoController> logger)
    {
        _service = service;
        _logger = logger;
    }

    /// <summary>
    /// List all products with pagination
    /// </summary>
    /// <param name="page">Page number (default: 0)</param>
    /// <param name="size">Page size (default: 20)</param>
    /// <param name="sort">Sort field and direction (e.g., "nome,asc")</param>
    /// <returns>Paginated list of products</returns>
    [HttpGet]
    [ProducesResponseType(typeof(PageResponse<ProdutoResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PageResponse<ProdutoResponseDTO>>> GetAll(
        [FromQuery] int page = 0,
        [FromQuery] int size = 20,
        [FromQuery] string sort = "id,asc")
    {
        var response = await _service.GetAllAsync(page, size, sort);
        return Ok(response);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>Product details</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponseDTO>> GetById(long id)
    {
        try
        {
            var response = await _service.GetByIdAsync(id);
            return Ok(response);
        }
        catch (ProdutoNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Get products by category
    /// </summary>
    /// <param name="categoria">Category name</param>
    /// <returns>List of products in the category</returns>
    [HttpGet("categoria/{categoria}")]
    [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProdutoResponseDTO>>> GetByCategoria(Categoria categoria)
    {
        var response = await _service.GetByCategoriaAsync(categoria);
        return Ok(response);
    }

    /// <summary>
    /// Get products by restaurant ID
    /// </summary>
    /// <param name="restauranteId">Restaurant ID</param>
    /// <returns>List of products for the restaurant</returns>
    [HttpGet("restaurante/{restauranteId}")]
    [ProducesResponseType(typeof(List<ProdutoResponseDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ProdutoResponseDTO>>> GetByRestauranteId(long restauranteId)
    {
        var response = await _service.GetByRestauranteIdAsync(restauranteId);
        return Ok(response);
    }

    /// <summary>
    /// Create a new product
    /// </summary>
    /// <param name="request">Product data</param>
    /// <returns>Created product</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProdutoResponseDTO>> Create([FromBody] ProdutoRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                Message = "Validation failed",
                Errors = errors
            });
        }

        var response = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>
    /// Update an existing product
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <param name="request">Updated product data</param>
    /// <returns>Updated product</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProdutoResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProdutoResponseDTO>> Update(long id, [FromBody] ProdutoRequestDTO request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();

            return BadRequest(new ErrorResponse
            {
                StatusCode = 400,
                Message = "Validation failed",
                Errors = errors
            });
        }

        try
        {
            var response = await _service.UpdateAsync(id, request);
            return Ok(response);
        }
        catch (ProdutoNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Delete a product
    /// </summary>
    /// <param name="id">Product ID</param>
    /// <returns>No content</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(long id)
    {
        try
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }
        catch (ProdutoNotFoundException ex)
        {
            return NotFound(new ErrorResponse
            {
                StatusCode = 404,
                Message = ex.Message
            });
        }
    }
}
