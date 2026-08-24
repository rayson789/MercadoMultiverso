namespace MercadoMultiverso.Catalog.Application.Products;

public sealed record GetProductsQuery(
    int Page,
    int PageSize,
    string? Search,
    Guid? CategoryId);
