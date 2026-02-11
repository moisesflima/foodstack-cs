namespace FoodStack.Produtos.Api.Exceptions;

public class ProdutoNotFoundException : Exception
{
    public ProdutoNotFoundException() : base("Produto not found")
    {
    }

    public ProdutoNotFoundException(string message) : base(message)
    {
    }

    public ProdutoNotFoundException(long id) : base($"Produto with ID {id} not found")
    {
    }

    public ProdutoNotFoundException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
