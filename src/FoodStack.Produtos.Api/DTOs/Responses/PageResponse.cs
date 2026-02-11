namespace FoodStack.Produtos.Api.DTOs.Responses;

public class PageResponse<T>
{
    public List<T> Content { get; set; } = new List<T>();
    public long TotalElements { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
    public bool HasNext { get; set; }
    public bool HasPrevious { get; set; }
}
