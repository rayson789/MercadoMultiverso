namespace MercadoMultiverso.Catalog.Api.Contracts.Products;

public sealed class GetProductsRequest
{
    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? Search { get; init; }
    public Guid? CategoryId { get; init; }
}
